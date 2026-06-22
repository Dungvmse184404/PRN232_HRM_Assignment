namespace HRM.Assignment.Identity.Application.Common.Models;

/// <summary>Tokens and identity returned after a successful login/refresh (FR-02).</summary>
public sealed record AuthResponse(
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles,
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken);
