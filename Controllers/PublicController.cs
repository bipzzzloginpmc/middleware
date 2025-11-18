using Microsoft.AspNetCore.Mvc;

namespace MiddleWare.Controllers;

/// <summary>
/// Public Controller - endpoints that don't require authentication.
/// These endpoints are accessible without the X-API-Key header.
/// </summary>
[ApiController]
[Route("api/public")]  // Route: /api/public
public class PublicController : ControllerBase
{
    // GET: api/public/info
    // This is a public endpoint (no authentication required)
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Message = "This is a public endpoint - no authentication required!",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0"
        });
    }

    // GET: api/public/status
    // Another public endpoint
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Status = "Online",
            ServerTime = DateTime.UtcNow
        });
    }
}

