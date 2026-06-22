using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Common.Abstractions;

/// <summary>A signed access token plus its absolute UTC expiry.</summary>
public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);

/// <summary>Issues JWT access tokens and opaque refresh tokens (FR-02).</summary>
public interface IJwtTokenGenerator
{
    AccessToken GenerateAccessToken(User user);

    /// <summary>A cryptographically random opaque refresh token.</summary>
    string GenerateRefreshToken();

    /// <summary>Lifetime of a refresh token, used to set its expiry.</summary>
    TimeSpan RefreshTokenLifetime { get; }
}
