using HRM.Assignment.Racing.Domain.Entries;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IRaceEntryRepository
{
    Task<RaceEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RaceEntry?> GetByRaceAndHorseAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default);
    Task<List<RaceEntry>> GetByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default);
    void Add(RaceEntry entry);
}
