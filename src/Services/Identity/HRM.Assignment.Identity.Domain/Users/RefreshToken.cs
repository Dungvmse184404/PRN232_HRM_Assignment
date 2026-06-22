using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Identity.Domain.Users;

/// <summary>
/// A refresh token issued to a user for renewing JWT access tokens
/// (FR-02). Child entity of the <see cref="User"/> aggregate.
/// </summary>
public sealed class RefreshToken : Entity<Guid>
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = default!;
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    // Required by EF Core.
    private RefreshToken() { }

    internal RefreshToken(Guid id, Guid userId, string token, DateTime expiresAtUtc)
        : base(id)
    {
        UserId = userId;
        Token = token;
        ExpiresAtUtc = expiresAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public bool IsActive => RevokedAtUtc is null && DateTime.UtcNow < ExpiresAtUtc;

    internal void Revoke() => RevokedAtUtc = DateTime.UtcNow;
}
