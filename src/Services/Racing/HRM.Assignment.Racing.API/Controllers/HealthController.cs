using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

[ApiController]
[Route("api/racing/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "racing", status = "healthy" });
}
