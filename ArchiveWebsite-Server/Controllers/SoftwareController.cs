using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using ArchiveWebsite_Server.Options;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoftwareController : Controller<Software>
    {
        private readonly ISoftwareRepository _softwarerepository;

        public SoftwareController(ISoftwareRepository repository) : base(repository)
        {
            _softwarerepository = repository;
        }
        
        // GET: api/Software
        [AllowAnonymous]
        [HttpGet]
        public override async Task<ActionResult<IEnumerable<Software>>> GetAll()
        {
            return Ok(await _softwarerepository.GetAllWithIncludesAsync());
        }

        // GET: api/Software/5
        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public override async Task<ActionResult<Software>> GetById(Guid id)
        {
            var software = await _softwarerepository.GetByIdWithIncludesAsync((Guid)id);

            if (software == null)
            {
                return NotFound();
            }

            return software;
        }
        
        // GET: api/Software/slug
        [AllowAnonymous]
        [HttpGet("{slug}")]
        public async Task<ActionResult<Software>> GetSoftwareBySlug(string slug)
        {
            var software = await _softwarerepository.GetBySlugWithIncludesAsync(slug);

            if (software == null)
            {
                return NotFound();
            }

            return software;
        }
    }
}
