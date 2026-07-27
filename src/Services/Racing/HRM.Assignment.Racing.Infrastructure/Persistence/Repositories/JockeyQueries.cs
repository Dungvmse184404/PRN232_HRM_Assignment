using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class JockeyQueries(
    RacingDbContext context,
    IUserLookupClient userLookup) : IJockeyQueries
{
    public async Task<PagedResult<JockeyDto>> GetJockeysAsync(
        string? search,
        JockeyStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Jockeys.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(j => j.FullName.Contains(search) || (j.LicenseNo != null && j.LicenseNo.Contains(search)));

        if (status is { } s)
            query = query.Where(j => j.Status == s);

        var totalCount = await query.CountAsync(cancellationToken);

        var jockeys = await query
            .OrderBy(j => j.FullName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var users = await userLookup.GetUsersByIdsAsync(
            jockeys.Select(j => j.UserId).ToArray(), cancellationToken);
        var items = jockeys.Select(j =>
        {
            users.TryGetValue(j.UserId, out var user);
            return JockeyDto.FromJockey(j, user?.Email, user?.FullName);
        }).ToList();
        return PagedResult<JockeyDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<JockeyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var j = await context.Jockeys.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return j is null ? null : JockeyDto.FromJockey(j);
    }

    public async Task<JockeyDto?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var j = await context.Jockeys.AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        return j is null ? null : JockeyDto.FromJockey(j);
    }
}
