using ArchiveWebsite_Server.Controllers;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArchiveWebsite_Server.Tests.Controllers;

public class VersionControllerTests
{
    [Test]
    public async Task GetAll_ReturnsVersionsFromRepository()
    {
        var versions = new[]
        {
            new SoftwareVersion { Id = Guid.NewGuid(), VersionNumber = "1.0" },
            new SoftwareVersion { Id = Guid.NewGuid(), VersionNumber = "2.0" }
        };
        var repository = new TestVersionRepository { Versions = versions };
        var controller = new VersionController(repository, new TestFileHandler());

        var result = await controller.GetAll();

        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult!.Value, Is.SameAs(versions));
        Assert.That(repository.GetAllWithIncludesCallCount, Is.EqualTo(1));
    }

    [Test]
    public async Task GetById_VersionExists_ReturnsVersion()
    {
        var id = Guid.NewGuid();
        var version = new SoftwareVersion { Id = id, VersionNumber = "1.0" };
        var repository = new TestVersionRepository { Version = version };
        var controller = new VersionController(repository, new TestFileHandler());

        var result = await controller.GetById(id);

        Assert.That(result.Value, Is.SameAs(version));
        Assert.That(repository.RequestedVersionId, Is.EqualTo(id));
    }

    [Test]
    public async Task GetById_VersionDoesNotExist_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        var repository = new TestVersionRepository();
        var controller = new VersionController(repository, new TestFileHandler());

        var result = await controller.GetById(id);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        Assert.That(repository.RequestedVersionId, Is.EqualTo(id));
    }

    [Test]
    public async Task DownloadReleaseNote_VersionExists_DelegatesToFileHandler()
    {
        var version = new SoftwareVersion { Id = Guid.NewGuid(), VersionNumber = "1.0" };
        var repository = new TestVersionRepository { Version = version };
        var expectedResult = new NoContentResult();
        var fileHandler = new TestFileHandler { Result = expectedResult };
        var controller = new VersionController(repository, fileHandler);

        var result = await controller.DownloadReleaseNote(version.Id);

        Assert.That(result, Is.SameAs(expectedResult));
        Assert.That(repository.RequestedVersionId, Is.EqualTo(version.Id));
        Assert.That(fileHandler.ServedVersion, Is.SameAs(version));
    }

    [Test]
    public async Task DownloadReleaseNote_VersionDoesNotExist_ReturnsNotFoundWithoutServingFile()
    {
        var id = Guid.NewGuid();
        var repository = new TestVersionRepository();
        var fileHandler = new TestFileHandler();
        var controller = new VersionController(repository, fileHandler);

        var result = await controller.DownloadReleaseNote(id);

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
        Assert.That(repository.RequestedVersionId, Is.EqualTo(id));
        Assert.That(fileHandler.ServedVersion, Is.Null);
    }

    private sealed class TestVersionRepository : IVersionRepository
    {
        public IEnumerable<SoftwareVersion> Versions { get; init; } = Array.Empty<SoftwareVersion>();
        public SoftwareVersion? Version { get; init; }
        public Guid? RequestedVersionId { get; private set; }
        public int GetAllWithIncludesCallCount { get; private set; }

        public Task<IEnumerable<SoftwareVersion>> GetAllWithIncludesAsync()
        {
            GetAllWithIncludesCallCount++;
            return Task.FromResult(Versions);
        }

        public Task<SoftwareVersion?> GetByIdWithIncludesAsync(Guid id)
        {
            RequestedVersionId = id;
            return Task.FromResult(Version);
        }

        public Task<IEnumerable<SoftwareVersion>> GetAllAsync() => Task.FromResult(Versions);

        public Task<SoftwareVersion?> GetByIdAsync(object id) => Task.FromResult(Version);

        public void Update(SoftwareVersion entity)
        {
        }

        public Task AddAsync(SoftwareVersion entity) => Task.CompletedTask;

        public void Delete(SoftwareVersion entity)
        {
        }

        public Task<bool> Exists(object id) => Task.FromResult(false);

        public Task SaveChangesAsync() => Task.CompletedTask;
    }

    private sealed class TestFileHandler : IFileHandler
    {
        public IActionResult Result { get; init; } = new NotFoundResult();
        public SoftwareVersion? ServedVersion { get; private set; }

        public IActionResult ServeFile(SoftwareVersion version)
        {
            ServedVersion = version;
            return Result;
        }

        public IActionResult ServeFile(VersionFile file, string type) => new NotFoundResult();

        public IActionResult PhysicalServeFile(string path, string name) => new NotFoundResult();
    }
}