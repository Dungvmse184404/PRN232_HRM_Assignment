using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IRaceRepository
{
    Task<Race?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsOverlappingAsync(Guid trackId, DateTime scheduledStart, DateTime? scheduledEnd, Guid? excludeRaceId = null, CancellationToken cancellationToken = default);
    Task<int> CountEntriesAsync(Guid raceId, CancellationToken cancellationToken = default);
    void Add(Race race);
}
