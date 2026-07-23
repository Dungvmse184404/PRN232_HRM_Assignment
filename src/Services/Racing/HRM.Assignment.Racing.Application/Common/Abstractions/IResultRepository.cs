using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IResultRepository
{
    Task<RaceResult?> GetRaceResultAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<RaceResult>> GetRaceResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default);
    Task<bool> HasResultsAsync(Guid raceId, CancellationToken cancellationToken = default);
    void AddRaceResult(RaceResult result);

    // --- Round results (mỗi vòng đua 1 thứ tự về đích riêng; cộng dồn thành hạng của cả cuộc đua) ---
    Task<IEnumerable<RaceRoundResult>> GetRoundResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default);
    void AddRoundResult(RaceRoundResult result);

    // --- Race report (FR-28) ---
    void AddRaceReport(RaceReport report);

    // --- Standings / leaderboard (FR-30/32) ---
    Task<List<TournamentStanding>>GetStandingsByTournamentAsync(Guid tournamentId,CancellationToken cancellationToken = default);
    void AddStanding(TournamentStanding standing);

    // --- Prizes (FR-31) ---
    void AddPrize(Prize price);
}
