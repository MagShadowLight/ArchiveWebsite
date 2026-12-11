using System.Security.Cryptography;
using ArchiveWebsite_Server.Controllers;
using ArchiveWebsite_Server.Enums;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using ArchiveWebsite_Server.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Tests.Controllers;

public class FileControllerTests
{
    [Test]
    public void DeleteStagingFile_OutsideStaging_ReturnsBadRequestAndPreservesFile()
    {
        var storageRoot = Path.Combine(Path.GetTempPath(), $"ArchiveWebsite-Server.Tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(storageRoot);
        var outsideFilePath = Path.Combine(storageRoot, "outside.txt");

        try
        {
            File.WriteAllText(outsideFilePath, "preserve this file");
            var controller = new FileController(
                new TestArchiveRepository(),
                new TestFileHandler(),
                Microsoft.Extensions.Options.Options.Create(new FileStorageOptions { RootPath = storageRoot }));

            var result = controller.DeleteStagingFile("outside.txt");

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(File.Exists(outsideFilePath), Is.True);
            Assert.That(File.ReadAllText(outsideFilePath), Is.EqualTo("preserve this file"));
        }
        finally
        {
            Directory.Delete(storageRoot, recursive: true);
        }
    }

    [Test]
    public async Task UploadFile_EmptyFile_ReturnsBadRequest()
    {
        using var storage = new TemporaryStorage();
        var controller = CreateController(storage.RootPath);
        var file = CreateFormFile("empty.txt", Array.Empty<byte>());

        var result = await controller.UploadFile(file);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UploadFile_FolderEscapesStaging_ReturnsBadRequest()
    {
        using var storage = new TemporaryStorage();
        var controller = CreateController(storage.RootPath);
        var file = CreateFormFile("upload.txt", "content"u8.ToArray());

        var result = await controller.UploadFile(file, "../outside");

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(File.Exists(Path.Combine(storage.RootPath, "outside", "upload.txt")), Is.False);
    }

    [Test]
    public async Task UploadFile_ValidFile_WritesContentsAndReturnsRelativePath()
    {
        using var storage = new TemporaryStorage();
        var controller = CreateController(storage.RootPath);
        var contents = "uploaded bytes"u8.ToArray();
        var file = CreateFormFile("upload.txt", contents);

        var result = await controller.UploadFile(file, "nested");

        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(GetPropertyValue(okResult!.Value, "path"), Is.EqualTo(Path.Combine("staging", "nested", "upload.txt")));
        Assert.That(GetPropertyValue(okResult.Value, "fileName"), Is.EqualTo("upload.txt"));
        Assert.That(File.ReadAllBytes(Path.Combine(storage.RootPath, "staging", "nested", "upload.txt")), Is.EqualTo(contents));
    }

    [Test]
    public async Task UploadFile_FileAlreadyExists_ReturnsConflictAndPreservesOriginal()
    {
        using var storage = new TemporaryStorage();
        var stagingPath = Path.Combine(storage.RootPath, "staging");
        Directory.CreateDirectory(stagingPath);
        var targetPath = Path.Combine(stagingPath, "upload.txt");
        File.WriteAllText(targetPath, "original");
        var controller = CreateController(storage.RootPath);
        var file = CreateFormFile("upload.txt", "replacement"u8.ToArray());

        var result = await controller.UploadFile(file);

        Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
        Assert.That(File.ReadAllText(targetPath), Is.EqualTo("original"));
    }

    [Test]
    public async Task Publish_SourceOutsideStaging_ReturnsBadRequest()
    {
        using var storage = new TemporaryStorage();
        File.WriteAllText(Path.Combine(storage.RootPath, "outside.exe"), "not staged");
        var controller = CreateController(storage.RootPath);

        var result = await controller.Publish("outside.exe", "file", "App", "1.0");

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Publish_MissingStagedFile_ReturnsNotFound()
    {
        using var storage = new TemporaryStorage();
        var controller = CreateController(storage.RootPath);

        var result = await controller.Publish(Path.Combine("staging", "missing.exe"), "file", "App", "1.0");

        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task Publish_Executable_MovesFileWritesChecksumAndReturnsMetadata()
    {
        using var storage = new TemporaryStorage();
        var stagedFilePath = Path.Combine(storage.RootPath, "staging", "setup.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(stagedFilePath)!);
        var contents = "executable contents"u8.ToArray();
        await File.WriteAllBytesAsync(stagedFilePath, contents);
        var controller = CreateController(storage.RootPath);

        var result = await controller.Publish(Path.Combine("staging", "setup.exe"), "file", "App", "1.0");

        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        var destinationPath = Path.Combine("file", "App", "1.0", "Windows", "setup.exe");
        var checksumPath = Path.Combine("file", "App", "1.0", "Windows", "checksum.txt");
        var expectedChecksum = Convert.ToHexString(SHA256.HashData(contents)).ToLowerInvariant();
        Assert.That(GetPropertyValue(okResult!.Value, "path"), Is.EqualTo(destinationPath));
        Assert.That(GetPropertyValue(okResult.Value, "checksumPath"), Is.EqualTo(checksumPath));
        Assert.That(GetPropertyValue(okResult.Value, "size"), Is.EqualTo(contents.Length));
        Assert.That(GetPropertyValue(okResult.Value, "Platform"), Is.EqualTo(Platform.Windows));
        Assert.That(File.ReadAllBytes(Path.Combine(storage.RootPath, destinationPath)), Is.EqualTo(contents));
        Assert.That(File.ReadAllText(Path.Combine(storage.RootPath, checksumPath)), Is.EqualTo($"{expectedChecksum} - setup.exe"));
        Assert.That(File.Exists(stagedFilePath), Is.False);
    }

    [Test]
    public async Task Publish_ReleaseNote_CopiesFileWithoutChecksum()
    {
        using var storage = new TemporaryStorage();
        var stagedFilePath = Path.Combine(storage.RootPath, "staging", "notes.md");
        Directory.CreateDirectory(Path.GetDirectoryName(stagedFilePath)!);
        var contents = "release notes"u8.ToArray();
        await File.WriteAllBytesAsync(stagedFilePath, contents);
        var controller = CreateController(storage.RootPath);

        var result = await controller.Publish(Path.Combine("staging", "notes.md"), "release-note", "App", "1.0");

        var destinationPath = Path.Combine("file", "App", "1.0", "notes.md");
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        Assert.That(((OkObjectResult)result).Value, Is.EqualTo(destinationPath));
        Assert.That(File.ReadAllBytes(Path.Combine(storage.RootPath, destinationPath)), Is.EqualTo(contents));
        Assert.That(File.Exists(Path.Combine(storage.RootPath, "file", "App", "1.0", "checksum.txt")), Is.False);
        Assert.That(File.Exists(stagedFilePath), Is.False);
    }

    [Test]
    public async Task DownloadFile_FileDoesNotExist_ReturnsNotFound()
    {
        using var storage = new TemporaryStorage();
        var repository = new TestArchiveRepository();
        var controller = CreateController(storage.RootPath, repository);
        var id = Guid.NewGuid();

        var result = await controller.DownloadFile(id);

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
        Assert.That(repository.RequestedId, Is.EqualTo(id));
    }

    [Test]
    public async Task DownloadFile_FileExists_DelegatesFileAndRequestedType()
    {
        using var storage = new TemporaryStorage();
        var file = new VersionFile { Id = Guid.NewGuid(), FileName = "setup.exe" };
        var repository = new TestArchiveRepository { File = file };
        var fileHandler = new TestFileHandler();
        var controller = CreateController(storage.RootPath, repository, fileHandler);

        var result = await controller.DownloadFile(file.Id, "checksum");

        Assert.That(result, Is.InstanceOf<NoContentResult>());
        Assert.That(fileHandler.ServedFile, Is.SameAs(file));
        Assert.That(fileHandler.ServedType, Is.EqualTo("checksum"));
    }

    [Test]
    public async Task DownloadFile_TypeOmitted_DelegatesDefaultFileType()
    {
        using var storage = new TemporaryStorage();
        var file = new VersionFile { Id = Guid.NewGuid(), FileName = "setup.exe" };
        var repository = new TestArchiveRepository { File = file };
        var fileHandler = new TestFileHandler();
        var controller = CreateController(storage.RootPath, repository, fileHandler);

        var result = await controller.DownloadFile(file.Id);

        Assert.That(result, Is.InstanceOf<NoContentResult>());
        Assert.That(fileHandler.ServedType, Is.EqualTo("file"));
    }

    [Test]
    public void DeleteStagingFile_ExistingFileInsideStaging_DeletesFileAndReturnsNoContent()
    {
        using var storage = new TemporaryStorage();
        var stagingPath = Path.Combine(storage.RootPath, "staging");
        Directory.CreateDirectory(stagingPath);
        var filePath = Path.Combine(stagingPath, "upload.txt");
        File.WriteAllText(filePath, "delete me");
        var controller = CreateController(storage.RootPath);

        var result = controller.DeleteStagingFile(Path.Combine("staging", "upload.txt"));

        Assert.That(result, Is.InstanceOf<NoContentResult>());
        Assert.That(File.Exists(filePath), Is.False);
    }

    [Test]
    public void DeleteStagingFile_MissingFile_ReturnsNotFound()
    {
        using var storage = new TemporaryStorage();
        Directory.CreateDirectory(Path.Combine(storage.RootPath, "staging"));
        var controller = CreateController(storage.RootPath);

        var result = controller.DeleteStagingFile(Path.Combine("staging", "missing.txt"));

        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    private static FileController CreateController(
        string storageRoot,
        TestArchiveRepository? repository = null,
        TestFileHandler? fileHandler = null)
    {
        var controller = new FileController(
            repository ?? new TestArchiveRepository(),
            fileHandler ?? new TestFileHandler(),
            Microsoft.Extensions.Options.Options.Create(new FileStorageOptions { RootPath = storageRoot }));
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }

    private static FormFile CreateFormFile(string fileName, byte[] contents)
    {
        var stream = new MemoryStream(contents);
        return new FormFile(stream, 0, contents.Length, "file", fileName);
    }

    private static object? GetPropertyValue(object? value, string propertyName) =>
        value?.GetType().GetProperty(propertyName)?.GetValue(value);

    private sealed class TemporaryStorage : IDisposable
    {
        public string RootPath { get; } = Path.Combine(Path.GetTempPath(), $"ArchiveWebsite-Server.Tests-{Guid.NewGuid():N}");

        public TemporaryStorage()
        {
            Directory.CreateDirectory(RootPath);
        }

        public void Dispose()
        {
            if (Directory.Exists(RootPath))
                Directory.Delete(RootPath, recursive: true);
        }
    }

    private sealed class TestArchiveRepository : IArchiveRepository<VersionFile>
    {
        public VersionFile? File { get; init; }
        public object? RequestedId { get; private set; }

        public Task<IEnumerable<VersionFile>> GetAllAsync() => Task.FromResult<IEnumerable<VersionFile>>(Array.Empty<VersionFile>());

        public Task<VersionFile?> GetByIdAsync(object id)
        {
            RequestedId = id;
            return Task.FromResult(File);
        }

        public void Update(VersionFile entity)
        {
        }

        public Task AddAsync(VersionFile entity) => Task.CompletedTask;

        public void Delete(VersionFile entity)
        {
        }

        public Task<bool> Exists(object id) => Task.FromResult(false);

        public Task SaveChangesAsync() => Task.CompletedTask;
    }

    private sealed class TestFileHandler : IFileHandler
    {
        public VersionFile? ServedFile { get; private set; }
        public string? ServedType { get; private set; }

        public IActionResult ServeFile(SoftwareVersion version) => new NotFoundResult();

        public IActionResult ServeFile(VersionFile file, string type)
        {
            ServedFile = file;
            ServedType = type;
            return new NoContentResult();
        }

        public IActionResult PhysicalServeFile(string path, string name) => new NotFoundResult();
    }
}