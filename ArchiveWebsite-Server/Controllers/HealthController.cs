using System.Diagnostics;
using ArchiveWebsite_Server.Context;
using ArchiveWebsite_Server.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Controllers;

[Route("api/[Controller]")]
[ApiController]
public class HealthController : ControllerBase
{
    private readonly ArchiveDBContext _context;
    private readonly IOptions<FileStorageOptions> _fileStorageOptions;

    public HealthController(ArchiveDBContext context, IOptions<FileStorageOptions> fileStorageOptions)
    {
        _context = context;
        _fileStorageOptions = fileStorageOptions;
    }
    
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetHealthCheck()
    {
        var dbStatus = "unknown";
        long dbTimes = 0;
        var sw = Stopwatch.StartNew();
        try
        {
            _context.Database.OpenConnection();
            sw.Stop();
            dbTimes = sw.ElapsedMilliseconds;
            if (dbTimes > 400)
                dbStatus = "Degraded";
            else
                dbStatus = "Healthy";
        }
        catch
        {
            dbStatus = "Unhealthy";
        }
        finally
        {
            _context.Database.CloseConnection();
        }

        var storageStatus = "Unknown";
        long storageTime = 0;
        sw = Stopwatch.StartNew();
        try
        {
            var root = _fileStorageOptions.Value.RootPath;
            if (!string.IsNullOrWhiteSpace(root) && Directory.Exists(root))
            {
                sw.Stop();
                storageTime = sw.ElapsedMilliseconds;
                if (storageTime > 400)
                    storageStatus = "Degraded";
                else
                    storageStatus = "Healthy";
            }
            else
            {
                storageStatus = "Unhealthy";
            }
        }
        catch
        {
            storageStatus = "Unhealthy";
        }

        return Ok(new
        {
            Status = "Healthy",
            Database = dbStatus,
            Storage = storageStatus,
            DatabaseTime = dbTimes,
            StorageTime = storageTime,
            LastChecked = DateTime.UtcNow
        });
    }
}