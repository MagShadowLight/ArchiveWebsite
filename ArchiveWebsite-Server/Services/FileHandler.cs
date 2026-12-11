using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using ArchiveWebsite_Server.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Services;

public class FileHandler(IOptions<FileStorageOptions> storageOptions, ILoggers logger) : IFileHandler
{
    private readonly FileStorageOptions _storageOptions = storageOptions.Value;
    private readonly ILoggers _logger = logger;

    public IActionResult ServeFile(SoftwareVersion version)
    {
        return PhysicalServeFile(version.ReleaseNotePath, Path.GetFileName(version.ReleaseNotePath));
    }
    
    public IActionResult ServeFile(VersionFile file, string type)
    {
        var (path, name) = type?.ToLowerInvariant() switch
        {
            "checksum" => (file.CheckSumPath, Path.GetFileName(file.CheckSumPath)),
            _ => (file.FilePath, file.FileName)
        };
        return PhysicalServeFile(path, name);
    }


    public IActionResult PhysicalServeFile(string path, string name)
    {
        if (string.IsNullOrWhiteSpace(path) ||
            string.IsNullOrWhiteSpace(name))
        {
            _logger.Error("File path or name is missing.");
            return new ObjectResult(new { message = "File path or name is missing." })
            {
                StatusCode = StatusCodes.Status404NotFound
            };
        }

        if (!StoragePathGuard.TryResolveUnderRoot(_storageOptions.RootPath, path, out var fullPath)
            || !StoragePathGuard.IsStrictlyWithinRoot(_storageOptions.RootPath, fullPath)
            || StoragePathGuard.HasReparsePointInPath(_storageOptions.RootPath, fullPath))
        {
            _logger.Error("The requested file path is outside the storage root.");
            return new ObjectResult(new { message = "File not found." })
            {
                StatusCode = StatusCodes.Status404NotFound
            };
        }

        if (!System.IO.File.Exists(fullPath))
        {
            _logger.Error($"File {name} does not exist.");
            return new ObjectResult(new { message = "File not found." })
            {
                StatusCode = StatusCodes.Status404NotFound
            };
        }

        var safeName = Path.GetFileName(name.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(safeName))
        {
            return new ObjectResult(new { message = "File not found." })
            {
                StatusCode = StatusCodes.Status404NotFound
            };
        }

        return new PhysicalFileResult(fullPath, "application/octet-stream")
        {
            FileDownloadName = safeName
        };
    }
}