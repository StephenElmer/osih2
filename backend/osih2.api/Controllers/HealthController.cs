using Microsoft.AspNetCore.Mvc;

namespace osih2.api.Controllers;

/// <summary>
/// Health check endpoint for service status monitoring.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Gets the health status of the API service.
    /// </summary>
    /// <returns>A status object indicating the service is healthy</returns>
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new { status = "healthy" });
    }
}
