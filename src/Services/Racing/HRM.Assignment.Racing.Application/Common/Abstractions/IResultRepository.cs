using HRM.Assignment.Racing.Domain.Results;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IResultRepository
{
    Task<RaceResult?> GetRaceResultAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<RaceResult>> GetRaceResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default);
    void AddRaceReport(RaceReport report);
}
