using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses.Enums;
using Microsoft.EntityFrameworkCore;
using HorseEntity = HRM.Assignment.Horse.Domain.Horses.Horse;

namespace HRM.Assignment.Horse.Infrastructure.Persistence.Repositories;

internal sealed class HorseQueries(HorseDbContext context) : IHorseQueries
{
    private readonly HorseDbContext _context = context;

    public async Task<PagedResult<HorseDto>> GetHorsesAsync(
        Guid? ownerUserId,
        string? search,
        HorseStatus? status,
        bool includeInactive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<HorseEntity> query = _context.Horses.AsNoTracking().Include(h => h.Documents);

        if (!includeInactive)
            query = query.Where(h => h.IsActive);

        if (ownerUserId is { } owner)
            query = query.Where(h => h.OwnerUserId == owner);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(h =>
                EF.Functions.ILike(h.Name, pattern) ||
                (h.Breed != null && EF.Functions.ILike(h.Breed, pattern)));
        }

        if (status is { } s)
            query = query.Where(h => h.Status == s);

        var totalCount = await query.CountAsync(cancellationToken);

        var horses = await query
            .OrderByDescending(h => h.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = horses.Select(HorseDto.FromHorse).ToList();
        return PagedResult<HorseDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<HorseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var horse = await _context.Horses
            .AsNoTracking()
            .Include(h => h.Documents)
            .FirstOrDefaultAsync(h => h.Id == id && h.IsActive, cancellationToken);

        return horse is null ? null : HorseDto.FromHorse(horse);
    }

    public Task<int> CountActiveByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken = default) =>
        _context.Horses
            .AsNoTracking()
            .Where(h => h.OwnerUserId == ownerUserId && h.IsActive)
            .CountAsync(cancellationToken);

    public async Task<IReadOnlyList<HorseSummaryDto>> GetSummariesByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return Array.Empty<HorseSummaryDto>();

        return await _context.Horses
            .AsNoTracking()
            .Where(h => ids.Contains(h.Id) && h.IsActive)
            .Select(h => new HorseSummaryDto(h.Id, h.Name, h.OwnerUserId, h.IsActive))
            .ToListAsync(cancellationToken);
    }
}
