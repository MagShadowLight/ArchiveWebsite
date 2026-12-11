using System.Security.Cryptography;
using ArchiveWebsite_Server.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly Guid _apiKey;

    public AuthController(IOptions<ApiKeyOptions> options)
    {
        _apiKey = options.Value.Key;
    }
    
    [AllowAnonymous]
    [HttpGet]
    public ActionResult Authenticate([FromHeader(Name = "API-Key")]Guid apiKey)
    {
        if (_apiKey != Guid.Empty
            && CryptographicOperations.FixedTimeEquals(apiKey.ToByteArray(), _apiKey.ToByteArray()))
        {
            return Ok();
        }
        return Unauthorized();
    }
}