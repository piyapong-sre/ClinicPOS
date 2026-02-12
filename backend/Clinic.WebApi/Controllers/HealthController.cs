using Microsoft.AspNetCore.Mvc;

namespace Clinic.WebApi.Controllers;

/// <summary>
/// Health check endpoints.
/// </summary>
[Route("[controller]")]
[ApiController]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Basic health check.
    /// </summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
}
