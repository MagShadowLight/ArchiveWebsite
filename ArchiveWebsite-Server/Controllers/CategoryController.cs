using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;

namespace ArchiveWebsite_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller<Category>
    {

        public CategoryController(IArchiveRepository<Category> repository) : base(repository)
        {
        }

        [AllowAnonymous]
        [HttpGet]
        public override Task<ActionResult<IEnumerable<Category>>> GetAll()
        {
            return base.GetAll();
        }
    }
}
