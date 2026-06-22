using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Identity.API.Controllers;

[ApiController]
[Route("api/identity/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "identity", status = "healthy" });
}
