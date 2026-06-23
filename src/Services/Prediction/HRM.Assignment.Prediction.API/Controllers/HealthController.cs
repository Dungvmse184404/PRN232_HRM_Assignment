using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Prediction.API.Controllers;

[ApiController]
[Route("api/prediction/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "prediction", status = "healthy" });
}
