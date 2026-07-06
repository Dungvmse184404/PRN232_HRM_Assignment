using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Entries;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class RaceEntryRepository(RacingDbContext context) : IRaceEntryRepository
{
    public Task<RaceEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.RaceEntries.FirstOrDefaultAsync(e => e.Id == id && e.IsActive, cancellationToken);

    public Task<RaceEntry?> GetByRaceAndHorseAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default) =>
        context.RaceEntries.FirstOrDefaultAsync(e => e.RaceId == raceId && e.HorseId == horseId && e.IsActive, cancellationToken);

    public Task<bool> ExistsAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default) =>
        context.RaceEntries.AnyAsync(e => e.RaceId == raceId && e.HorseId == horseId && e.IsActive, cancellationToken);

    public Task<List<RaceEntry>> GetByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.RaceEntries.Where(e => e.RaceId == raceId && e.IsActive).ToListAsync(cancellationToken);

    public void Add(RaceEntry entry) => context.RaceEntries.Add(entry);
}
