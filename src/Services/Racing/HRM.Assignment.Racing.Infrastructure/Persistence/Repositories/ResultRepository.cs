using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class ResultRepository(RacingDbContext context) : IResultRepository
{
    // --- Race results ---
    public Task<RaceResult?> GetRaceResultAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Set<RaceResult>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IEnumerable<RaceResult>> GetRaceResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        await context.Set<RaceResult>().Where(x => x.RaceId == raceId).ToListAsync(cancellationToken);

    public Task<bool> HasResultsAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.Set<RaceResult>().AnyAsync(x => x.RaceId == raceId, cancellationToken);

    public void AddRaceResult(RaceResult result) => context.Set<RaceResult>().Add(result);

    // --- Round results (JOIN qua RaceRound.RaceId vì RaceRoundResult chỉ lưu RoundId) ---
    public async Task<IEnumerable<RaceRoundResult>> GetRoundResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        await (
            from rr in context.Set<RaceRoundResult>()
            join round in context.Set<RaceRound>() on rr.RoundId equals round.Id
            where round.RaceId == raceId
            select rr
        ).ToListAsync(cancellationToken);

    public void AddRoundResult(RaceRoundResult result) => context.Set<RaceRoundResult>().Add(result);

    // --- Race report ---
    public void AddRaceReport(RaceReport report) => context.Set<RaceReport>().Add(report);

    // --- Standings ---
    public async Task<List<TournamentStanding>> GetStandingsByTournamentAsync(Guid tournamentId, CancellationToken cancellationToken = default) =>
        await context.Set<TournamentStanding>()
            .Where(x => x.TournamentId == tournamentId)
            .ToListAsync(cancellationToken);

    public void AddStanding(TournamentStanding standing) => context.Set<TournamentStanding>().Add(standing);

    // --- Prizes ---
    public void AddPrize(Prize prize) => context.Set<Prize>().Add(prize);
}
