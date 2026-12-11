
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;

namespace ArchiveWebsite_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VersionController : Controller<SoftwareVersion>
    {
        private readonly IVersionRepository _versionRepository;
        private readonly IFileHandler _fileHandler;

        public VersionController(IVersionRepository repository,
            IFileHandler fileHandler) : base(repository)
        {
            _versionRepository = repository;
            _fileHandler = fileHandler;
        }

        // GET: api/Version
        [AllowAnonymous]
        [HttpGet]
        public override async Task<ActionResult<IEnumerable<SoftwareVersion>>> GetAll()
        {
            return Ok(await _versionRepository.GetAllWithIncludesAsync());
        }

        // GET: api/Version/5
        [AllowAnonymous]
        [HttpGet("{id}")]
        public override async Task<ActionResult<SoftwareVersion>> GetById(Guid id)
        {
            var softwareVersion = await _versionRepository.GetByIdWithIncludesAsync(id);

            if (softwareVersion == null)
            {
                return NotFound();
            }

            return softwareVersion;
        }
        
        // GET: api/Version/Download/5?type=5
        [AllowAnonymous]
        [HttpGet("Download/{id}")]
        public async Task<IActionResult> DownloadReleaseNote(Guid id, [FromQuery] string? type = "releasenote")
        {
            var version = await _versionRepository.GetByIdWithIncludesAsync(id);
            
            if (version is null)
                return NotFound();
            
            return _fileHandler.ServeFile(version);
        }
    }
}
