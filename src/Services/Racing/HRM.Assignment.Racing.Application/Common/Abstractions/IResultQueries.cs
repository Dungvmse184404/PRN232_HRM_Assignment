using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IResultQueries
{
    Task<IEnumerable<RaceResultDto>> GetRaceResultsAsync(Guid raceId, CancellationToken cancellationToken = default);
    Task<RaceReportDto?> GetRaceReportAsync(Guid raceId, CancellationToken cancellationToken = default);

    // --- Round results (kết quả theo từng vòng đua + tổng điểm) ---
    Task<RaceRoundResultsDto> GetRoundResultsAsync(Guid raceId, CancellationToken cancellationToken = default);

    // --- FR-29/30/31/32 read models (published-results based) ---
    Task<RaceResultsSummaryDto?> GetRaceResultsSummaryAsync(
        Guid raceId, bool includeUnpublished, CancellationToken cancellationToken = default);

    Task<List<TournamentStandingRowDto>> GetTournamentStandingsAsync(
        Guid tournamentId, CancellationToken cancellationToken = default);

    Task<HorseResultsDto> GetHorseResultsAsync(
        Guid horseId, Guid? tournamentId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<JockeyPerformanceDto> GetJockeyPerformanceAsync(
        Guid jockeyId, Guid? tournamentId, CancellationToken cancellationToken = default);
}
