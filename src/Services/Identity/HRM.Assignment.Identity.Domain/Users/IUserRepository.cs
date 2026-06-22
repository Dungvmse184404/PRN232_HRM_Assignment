namespace HRM.Assignment.Identity.Domain.Users;

/// <summary>
/// Persistence boundary for the <see cref="User"/> aggregate. Implemented
/// in Infrastructure. Only operates on active (not soft-deleted) accounts
/// unless stated otherwise.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Loads the user owning an active refresh token, with tokens included.</summary>
    Task<User?> GetByRefreshTokenAsync(string token, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    void Add(User user);
}
