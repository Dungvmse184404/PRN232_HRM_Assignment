using HRM.Assignment.Identity.API.Common;
using HRM.Assignment.Identity.API.Contracts;
using HRM.Assignment.Identity.Application.Features.Users.AssignRoles;
using HRM.Assignment.Identity.Application.Features.Users.DeleteUser;
using HRM.Assignment.Identity.Application.Features.Users.GetUserById;
using HRM.Assignment.Identity.Application.Features.Users.GetUsers;
using HRM.Assignment.Identity.Application.Features.Users.LockUser;
using HRM.Assignment.Identity.Application.Features.Users.UnlockUser;
using HRM.Assignment.Identity.Domain.Users.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Identity.API.Controllers;

/// <summary>Admin account management (FR-04, FR-05). Requires the Admin role.</summary>
[ApiController]
[Route("api/identity/users")]
[Authorize(Roles = nameof(Role.Admin))]
public sealed class UsersController(ISender sender) : ControllerBase
{
    /// <summary>List/search accounts by email or role, paged (FR-04 TC02).</summary>
    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] Role? role,
        [FromQuery] bool includeInactive = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetUsersQuery(search, role, includeInactive, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Lock an account (FR-04).</summary>
    [HttpPost("{id:guid}/lock")]
    public async Task<IActionResult> Lock(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LockUserCommand(id), cancellationToken);
        return result.ToActionResult("Đã khóa tài khoản.");
    }

    /// <summary>Unlock an account (FR-04).</summary>
    [HttpPost("{id:guid}/unlock")]
    public async Task<IActionResult> Unlock(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UnlockUserCommand(id), cancellationToken);
        return result.ToActionResult("Đã mở khóa tài khoản.");
    }

    /// <summary>Soft-delete an account (FR-04).</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteUserCommand(id), cancellationToken);
        return result.ToActionResult("Đã xóa tài khoản.");
    }

    /// <summary>Replace a user's roles (FR-05).</summary>
    [HttpPut("{id:guid}/roles")]
    public async Task<IActionResult> AssignRoles(Guid id, AssignRolesRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AssignRolesCommand(id, request.Roles), cancellationToken);
        return result.ToActionResult("Đã cập nhật vai trò.");
    }
}
