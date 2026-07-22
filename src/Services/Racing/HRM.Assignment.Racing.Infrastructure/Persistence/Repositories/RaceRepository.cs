using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Races;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class RaceRepository(RacingDbContext context) : IRaceRepository
{
    public Task<Race?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Races
            .Include(r => r.Rounds)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<bool> IsOverlappingAsync(Guid trackId, DateTime scheduledStart, DateTime? scheduledEnd, Guid? excludeRaceId = null, CancellationToken cancellationToken = default)
    {
        var query = context.Races.Where(r => r.TrackId == trackId);

        if (excludeRaceId.HasValue)
            query = query.Where(r => r.Id != excludeRaceId.Value);

        // Overlap: existing race starts before new race ends AND new race starts before existing race ends
        var effectiveEnd = scheduledEnd ?? scheduledStart.AddHours(2);
        return query.AnyAsync(r =>
            r.ScheduledStart < effectiveEnd &&
            scheduledStart < (r.ScheduledEnd ?? r.ScheduledStart.AddHours(2)), cancellationToken);
    }

    public Task<int> CountEntriesAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.RaceEntries.CountAsync(e => e.RaceId == raceId, cancellationToken);

    public void Add(Race race) => context.Races.Add(race);
}
