using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.GetTournamentById;

public sealed record GetTournamentByIdQuery(Guid TournamentId) : IQuery<TournamentDto>;

internal sealed class GetTournamentByIdHandler(ITournamentQueries queries)
    : IQueryHandler<GetTournamentByIdQuery, TournamentDto>
{
    public async Task<Result<TournamentDto>> Handle(GetTournamentByIdQuery query, CancellationToken cancellationToken)
    {
        var tournament = await queries.GetByIdAsync(query.TournamentId, cancellationToken);
        if (tournament is null)
            return Result.Failure<TournamentDto>(TournamentErrors.NotFound(query.TournamentId));

        return tournament;
    }
}
