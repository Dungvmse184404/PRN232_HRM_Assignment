using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users;
using HRM.Assignment.Identity.Domain.Users.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Identity.Infrastructure.Persistence.Repositories;

internal sealed class UserQueries(IdentityDbContext context) : IUserQueries
{
    private readonly IdentityDbContext _context = context;

    public async Task<PagedResult<UserDto>> GetUsersAsync(
        string? search,
        Role? role,
        bool includeInactive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<User> query = _context.Users.AsNoTracking();

        if (!includeInactive)
            query = query.Where(u => u.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(u =>
                EF.Functions.ILike(u.Email, pattern) ||
                EF.Functions.ILike(u.FullName, pattern) ||
                (u.Phone != null && EF.Functions.ILike(u.Phone, pattern)));
        }

        if (role is { } r && r != Role.None)
            query = query.Where(u => (u.Roles & r) == r); // matches "roles & X = X"

        var totalCount = await query.CountAsync(cancellationToken);

        var users = await query
            .OrderByDescending(u => u.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = users.Select(UserDto.FromUser).ToList();
        return PagedResult<UserDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id && u.IsActive, cancellationToken);

        return user is null ? null : UserDto.FromUser(user);
    }

    public async Task<IReadOnlyList<UserDto>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return Array.Empty<UserDto>();

        var users = await _context.Users
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id) && u.IsActive)
            .ToListAsync(cancellationToken);

        return users.Select(UserDto.FromUser).ToList();
    }
}
