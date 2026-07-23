using HRM.Assignment.Identity.API.Common;
using HRM.Assignment.Identity.Application.Features.Users.SearchJockeys;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Identity.API.Controllers;

/// <summary>
/// Tra cứu tài khoản Jockey để Horse Owner chọn người gửi lời mời (FR-16).
/// Tách riêng khỏi <see cref="UsersController"/> (Admin-only) — chỉ trả về dữ liệu tối thiểu, vai trò khóa cứng Jockey.
/// </summary>
[ApiController]
[Route("api/identity/jockeys")]
[Authorize(Roles = "HorseOwner")]
public sealed class JockeyDirectoryController(ISender sender) : ControllerBase
{
    /// <summary>Tìm gần đúng theo tên, email hoặc số điện thoại — chỉ tài khoản đang hoạt động, vai trò Jockey.</summary>
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new SearchJockeysQuery(search, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }
}
