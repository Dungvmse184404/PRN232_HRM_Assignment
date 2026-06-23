using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Horse.API.Controllers;

[ApiController]
[Route("api/horse/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "horse", status = "healthy" });
}
