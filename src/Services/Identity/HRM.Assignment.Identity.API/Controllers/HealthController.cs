using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Identity.API.Controllers;

[ApiController]
[Route("api/identity/[controller]")]
public sealed class HealthController : ControllerBase
{
    /// <summary>
    /// Kiểm tra kết nối và trạng thái của dịch vụ Identity.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "identity", status = "healthy" });
}
