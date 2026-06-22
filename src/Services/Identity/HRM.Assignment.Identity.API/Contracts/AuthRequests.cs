using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.API.Contracts;

/// <summary>Self-registration payload (FR-01). Roles accept names or bitmask values.</summary>
public sealed record RegisterRequest(
    string Email,
    string Password,
    string FullName,
    string? Phone,
    List<Role> Roles);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

/// <summary>Admin role assignment payload (FR-05).</summary>
public sealed record AssignRolesRequest(List<Role> Roles);
