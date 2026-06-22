using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Identity.Domain.Users.Enums;
using HRM.Assignment.Identity.Domain.Users.Events;

namespace HRM.Assignment.Identity.Domain.Users;

/// <summary>
/// A system account. Aggregate root for everything in the Identity
/// bounded context. Self-registers as <see cref="UserStatus.Active"/>
/// (ADR-0003); roles are stored as a bitmask (ADR-0002); deletion is a
/// soft delete via <see cref="IsActive"/> (ADR-0004).
/// </summary>
public sealed class User : AggregateRoot<Guid>
{
    private readonly List<RefreshToken> _refreshTokens = new();

    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string? Phone { get; private set; }
    public Role Roles { get; private set; }
    public UserStatus Status { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    // Required by EF Core.
    private User() { }

    private User(Guid id, string email, string passwordHash, string fullName, string? phone, Role roles)
        : base(id)
    {
        Email = email;
        PasswordHash = passwordHash;
        FullName = fullName;
        Phone = phone;
        Roles = roles;
        Status = UserStatus.Active;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a new account, already Active (FR-01). <paramref name="email"/>
    /// is expected normalized (trimmed, lower-cased) by the caller.
    /// </summary>
    public static User Register(string email, string passwordHash, string fullName, string? phone, Role roles)
    {
        var user = new User(Guid.NewGuid(), email, passwordHash, fullName, phone, roles);
        user.RaiseDomainEvent(new UserRegisteredDomainEvent(user.Id, email, fullName, roles));
        return user;
    }

    public bool HasRole(Role role) => (Roles & role) == role && role != Role.None;

    public bool IsLocked => Status == UserStatus.Locked;

    /// <summary>Locks the account so it can no longer sign in (FR-04).</summary>
    public void Lock()
    {
        if (Status == UserStatus.Locked)
            return;

        Status = UserStatus.Locked;
        Touch();
        RevokeAllRefreshTokens();
        RaiseDomainEvent(new UserLockedDomainEvent(Id));
    }

    /// <summary>Unlocks a previously locked account (FR-04).</summary>
    public void Unlock()
    {
        if (Status == UserStatus.Active)
            return;

        Status = UserStatus.Active;
        Touch();
    }

    /// <summary>Soft-deletes the account (ADR-0004); login queries exclude it.</summary>
    public void SoftDelete()
    {
        if (!IsActive)
            return;

        IsActive = false;
        Touch();
        RevokeAllRefreshTokens();
    }

    /// <summary>Replaces the user's roles with <paramref name="roles"/> (FR-05).</summary>
    public void AssignRoles(Role roles)
    {
        if (Roles == roles)
            return;

        Roles = roles;
        Touch();
        RaiseDomainEvent(new UserRoleAssignedDomainEvent(Id, roles));
    }

    public RefreshToken IssueRefreshToken(string token, DateTime expiresAtUtc)
    {
        var refreshToken = new RefreshToken(Guid.NewGuid(), Id, token, expiresAtUtc);
        _refreshTokens.Add(refreshToken);
        return refreshToken;
    }

    public void RevokeRefreshToken(RefreshToken token) => token.Revoke();

    public void RevokeAllRefreshTokens()
    {
        foreach (var token in _refreshTokens.Where(t => t.IsActive))
            token.Revoke();
    }

    private void Touch() => UpdatedAtUtc = DateTime.UtcNow;
}
