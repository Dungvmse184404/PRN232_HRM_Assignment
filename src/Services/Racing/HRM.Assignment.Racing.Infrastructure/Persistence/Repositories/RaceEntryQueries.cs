using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using EntryEntity = HRM.Assignment.Racing.Domain.Entries.RaceEntry;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class RaceEntryQueries(RacingDbContext context) : IRaceEntryQueries
{
    public async Task<PagedResult<RaceEntryDto>> GetEntriesAsync(
        Guid? raceId,
        Guid? horseId,
        Guid? ownerUserId,
        Guid? jockeyId,
        EntryStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<EntryEntity> query = context.RaceEntries.AsNoTracking()
            .Where(e => e.IsActive);

        if (raceId is { } rid)
            query = query.Where(e => e.RaceId == rid);

        if (horseId is { } hid)
            query = query.Where(e => e.HorseId == hid);

        if (ownerUserId is { } oid)
            query = query.Where(e => e.OwnerUserId == oid);

        if (jockeyId is { } jid)
            query = query.Where(e => e.JockeyId == jid);

        if (status is { } s)
            query = query.Where(e => e.Status == s);

        var totalCount = await query.CountAsync(cancellationToken);

        var entries = await query
            .OrderByDescending(e => e.RegisteredAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = entries.Select(e =>
        {
            var raceName = context.Races.Where(r => r.Id == e.RaceId).Select(r => r.Name).FirstOrDefault() ?? "";
            return RaceEntryDto.FromEntry(e, raceName);
        }).ToList();

        return PagedResult<RaceEntryDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<RaceEntryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var e = await context.RaceEntries.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive, cancellationToken);

        if (e is null) return null;

        var raceName = await context.Races.Where(r => r.Id == e.RaceId).Select(r => r.Name).FirstOrDefaultAsync(cancellationToken) ?? "";
        return RaceEntryDto.FromEntry(e, raceName);
    }
}
