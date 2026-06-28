using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IResultQueries
{
    Task<IEnumerable<RaceResultDto>> GetRaceResultsAsync(Guid raceId, CancellationToken cancellationToken = default);
    Task<RaceReportDto?> GetRaceReportAsync(Guid raceId, CancellationToken cancellationToken = default);
}
