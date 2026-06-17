using Microsoft.AspNetCore.Mvc;

namespace Assignment.Catalog.API.Controllers;

[ApiController]
[Route("api/catalog/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "catalog", status = "healthy" });
}
