using Microsoft.AspNetCore.Mvc;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;

namespace ArchiveWebsite_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreenshotController : Controller<Screenshot>
    {
        public ScreenshotController(IArchiveRepository<Screenshot> repository) : base(repository)
        {
        }
    }
}
