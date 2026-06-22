using HRM.Assignment.Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Identity.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(IdentityDbContext context) : IUserRepository
{
    private readonly IdentityDbContext _context = context;

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == id && u.IsActive, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken);

    public Task<User?> GetByRefreshTokenAsync(string token, CancellationToken cancellationToken = default) =>
        _context.Users
            .Include(u => u.RefreshTokens)
            .Where(u => u.IsActive)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token), cancellationToken);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Users.AnyAsync(u => u.Email == email && u.IsActive, cancellationToken);

    public void Add(User user) => _context.Users.Add(user);
}
