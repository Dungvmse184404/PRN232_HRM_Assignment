using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.GetTournamentStandings;

/// <summary>FR-30 — bảng xếp hạng giải đấu (theo ngựa), sắp xếp Points desc, Wins desc, Top3 desc, HorseId asc.</summary>
public sealed record GetTournamentStandingsQuery(Guid TournamentId) : IQuery<List<TournamentStandingRowDto>>;

internal sealed class GetTournamentStandingsHandler(
    IResultQueries results,
    ITournamentQueries tournaments) : IQueryHandler<GetTournamentStandingsQuery, List<TournamentStandingRowDto>>
{
    public async Task<Result<List<TournamentStandingRowDto>>> Handle(
        GetTournamentStandingsQuery query, CancellationToken cancellationToken)
    {
        var tournament = await tournaments.GetByIdAsync(query.TournamentId, cancellationToken);
        if (tournament is null)
            return Result.Failure<List<TournamentStandingRowDto>>(TournamentErrors.NotFound(query.TournamentId));

        return await results.GetTournamentStandingsAsync(query.TournamentId, cancellationToken);
    }
}
