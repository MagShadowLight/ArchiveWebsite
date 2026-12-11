using System.Security.Cryptography;
using ArchiveWebsite_Server.Enums;
using Microsoft.AspNetCore.Mvc;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using ArchiveWebsite_Server.Options;
using ArchiveWebsite_Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : Controller<VersionFile>
    {
        private readonly IFileHandler _fileHandler;
        private readonly FileStorageOptions _options;

        public FileController(IArchiveRepository<VersionFile> repository,
            IFileHandler fileHandler,
            IOptions<FileStorageOptions> options) : base(repository)
        {
            _fileHandler = fileHandler;
            _options = options.Value;
        }
        
        // GET: api/file/Download/5
        [AllowAnonymous]
        [HttpGet("Download/{id:guid}")]
        public async Task<IActionResult> DownloadFile(Guid id, [FromQuery] string? type = "file")
        {
            var file = await _repository.GetByIdAsync(id);
            
            if (file is null) 
                return NotFound();
            
            return _fileHandler.ServeFile(file, type!);
        }
        // POST: api/file/Upload
        [HttpPost("Upload")]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromQuery] string? folder = null)
        {
            if (file is null || file.Length == 0)
                return BadRequest("File is empty");

            if (!StoragePathGuard.TryResolveUnderRoot(_options.RootPath, "staging", out var stagingRoot))
                return StatusCode(StatusCodes.Status500InternalServerError);

            var stagingPath = stagingRoot;
            if (!string.IsNullOrWhiteSpace(folder)
                && (!StoragePathGuard.TryResolveUnderRoot(stagingRoot, folder, out stagingPath)
                    || !StoragePathGuard.IsStrictlyWithinRoot(stagingRoot, stagingPath)))
            {
                return BadRequest("Invalid upload folder.");
            }

            if (StoragePathGuard.HasReparsePointInPath(_options.RootPath, stagingPath))
                return BadRequest("Invalid upload folder.");

            Directory.CreateDirectory(stagingPath);

            var fileName = Path.GetFileName(file.FileName.Replace('\\', '/'));
            if (string.IsNullOrWhiteSpace(fileName)
                || fileName is "." or ".."
                || fileName.Length > 255
                || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return BadRequest("Invalid file name.");
            }

            var filePath = Path.Combine(stagingPath, fileName);
            if (!StoragePathGuard.TryResolveUnderRoot(stagingRoot, filePath, out filePath)
                || !StoragePathGuard.IsStrictlyWithinRoot(stagingRoot, filePath)
                || StoragePathGuard.HasReparsePointInPath(_options.RootPath, filePath))
            {
                return BadRequest("Invalid upload path.");
            }

            try
            {
                await using var stream = new FileStream(filePath, FileMode.CreateNew);
                await file.CopyToAsync(stream, HttpContext.RequestAborted);
            }
            catch (IOException)
            {
                return Conflict("A file with that name already exists.");
            }

            return Ok(new
            {
                path = Path.GetRelativePath(Path.GetFullPath(_options.RootPath), filePath),
                fileName = fileName
            });
        }

        // POST: api/file/publish
        [HttpPost("Publish")]
        public async Task<IActionResult> Publish(string path, [FromQuery] string type, [FromQuery] string softwareName, [FromQuery] string versionNumber)
        {
            if (string.IsNullOrWhiteSpace(path)
                || !IsSafePathSegment(softwareName)
                || !IsSafePathSegment(versionNumber)
                || type is not ("file" or "release-note"))
            {
                return BadRequest("Invalid publish request.");
            }

            if (!StoragePathGuard.TryResolveUnderRoot(_options.RootPath, "staging", out var stagingRoot)
                || !StoragePathGuard.TryResolveUnderRoot(_options.RootPath, path, out var sourcePath)
                || !StoragePathGuard.IsStrictlyWithinRoot(stagingRoot, sourcePath)
                || StoragePathGuard.HasReparsePointInPath(_options.RootPath, sourcePath))
            {
                return BadRequest("The source file must be inside staging.");
            }

            if (!System.IO.File.Exists(sourcePath))
                return NotFound("Staged file not found.");

            var fileName = Path.GetFileName(sourcePath);
            var relativeDirectory = Path.Combine("file", softwareName, versionNumber);
            if (type == "release-note")
            {
                var releaseDirectory = ResolveDestinationDirectory(relativeDirectory);
                if (releaseDirectory is null)
                    return BadRequest("Invalid publish destination.");

                Directory.CreateDirectory(releaseDirectory);
                var releasePath = Path.Combine(releaseDirectory, fileName);
                if (!StoragePathGuard.TryResolveUnderRoot(_options.RootPath, releasePath, out releasePath)
                    || StoragePathGuard.HasReparsePointInPath(_options.RootPath, releasePath))
                {
                    return BadRequest("Invalid publish destination.");
                }

                System.IO.File.Copy(sourcePath, releasePath);
                System.IO.File.Delete(sourcePath);
                return Ok(Path.GetRelativePath(Path.GetFullPath(_options.RootPath), releasePath));
            }

            var platform = Platform.Sources;
            var platformDirectory = "Other";
            switch (Path.GetExtension(sourcePath).ToLowerInvariant())
            {
                case ".exe":
                    platformDirectory = "Windows";
                    platform = Platform.Windows;
                    break;
                case ".appimage":
                    platformDirectory = "Linux";
                    platform = Platform.Linux;
                    break;
                case ".zip":
                    platformDirectory = "src";
                    break;
                case ".app":
                    platformDirectory = "Mac";
                    platform = Platform.MacOs;
                    break;
            }
            var destinationDirectory = ResolveDestinationDirectory(Path.Combine(relativeDirectory, platformDirectory));
            if (destinationDirectory is null)
                return BadRequest("Invalid publish destination.");

            Directory.CreateDirectory(destinationDirectory);
            if (StoragePathGuard.HasReparsePointInPath(_options.RootPath, destinationDirectory))
                return BadRequest("Invalid publish destination.");

            var destinationPath = Path.Combine(destinationDirectory, fileName);
            var checksumPath = Path.Combine(destinationDirectory, "checksum.txt");
            if (!StoragePathGuard.TryResolveUnderRoot(_options.RootPath, destinationPath, out destinationPath)
                || !StoragePathGuard.TryResolveUnderRoot(_options.RootPath, checksumPath, out checksumPath)
                || StoragePathGuard.HasReparsePointInPath(_options.RootPath, destinationPath)
                || StoragePathGuard.HasReparsePointInPath(_options.RootPath, checksumPath))
            {
                return BadRequest("Invalid publish destination.");
            }

            await using var stream = System.IO.File.OpenRead(sourcePath);
            var checksum = Convert.ToHexString(
                    await SHA256.HashDataAsync(stream, HttpContext.RequestAborted))
                .ToLowerInvariant();
            await System.IO.File.WriteAllTextAsync(checksumPath, $"{checksum} - {fileName}", HttpContext.RequestAborted);
            System.IO.File.Copy(sourcePath, destinationPath);
            System.IO.File.Delete(sourcePath);
            return Ok(new
            {
                checksumPath = Path.GetRelativePath(Path.GetFullPath(_options.RootPath), checksumPath),
                path = Path.GetRelativePath(Path.GetFullPath(_options.RootPath), destinationPath),
                size = new FileInfo(destinationPath).Length,
                Platform = platform
            });
        }
        
        // DELETE: /api/file/staging/
        [HttpDelete("Staging")]
        public IActionResult DeleteStagingFile([FromQuery] string path)
        {
            if (!StoragePathGuard.TryResolveUnderRoot(_options.RootPath, "staging", out var stagingRoot)
                || !StoragePathGuard.TryResolveUnderRoot(_options.RootPath, path, out var fullPath)
                || !StoragePathGuard.IsStrictlyWithinRoot(stagingRoot, fullPath)
                || StoragePathGuard.HasReparsePointInPath(_options.RootPath, fullPath))
            {
                return BadRequest("Invalid path.");
            }
            
            if (!System.IO.File.Exists(fullPath))
                return NotFound("File not found.");

            System.IO.File.Delete(fullPath);
            return NoContent();
        }

        private string? ResolveDestinationDirectory(string relativePath)
        {
            if (!StoragePathGuard.TryResolveUnderRoot(_options.RootPath, relativePath, out var destination)
                || !StoragePathGuard.IsStrictlyWithinRoot(_options.RootPath, destination)
                || StoragePathGuard.HasReparsePointInPath(_options.RootPath, destination))
            {
                return null;
            }

            return destination;
        }

        private static bool IsSafePathSegment(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                   && value is not ("." or "..")
                   && value.Length <= 255
                   && !value.Contains('/')
                   && !value.Contains('\\')
                   && value.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }
    }
}
