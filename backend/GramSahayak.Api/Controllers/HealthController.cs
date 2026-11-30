using Microsoft.AspNetCore.Mvc;

namespace GramSahayak.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "healthy", service = "Gram Sahayak API", timestamp = DateTimeOffset.UtcNow });
}
