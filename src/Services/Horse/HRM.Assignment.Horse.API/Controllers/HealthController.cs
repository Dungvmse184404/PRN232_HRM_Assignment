using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Horse.API.Controllers;

[ApiController]
[Route("api/horse/[controller]")]
public sealed class HealthController : ControllerBase
{
    /// <summary>
    /// Kiểm tra kết nối và trạng thái của dịch vụ Horse.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "horse", status = "healthy" });
}
