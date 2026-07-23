using HRM.Assignment.Identity.Domain.Users;
using HRM.Assignment.Identity.Application.Common;

namespace HRM.Assignment.Identity.Application.Common.Models;

/// <summary>Read model of an account returned by queries (FR-04).</summary>
public sealed record UserDto(
    Guid Id,
    string Email,
    string FullName,
    string? Phone,
    int Roles,
    IReadOnlyList<string> RoleNames,
    string Status,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    // Enriched via gRPC (Horse.HorseLookup) - null unless the caller opted in (GetUserById).
    int? HorseCount = null)
{
    public static UserDto FromUser(User user) => new(
        user.Id,
        user.Email,
        user.FullName,
        user.Phone,
        (int)user.Roles,
        user.Roles.ToNames(),
        user.Status.ToString(),
        user.IsActive,
        user.CreatedAtUtc,
        user.UpdatedAtUtc);
}
