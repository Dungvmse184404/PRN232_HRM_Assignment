using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.GetTournaments;

public sealed record GetTournamentsQuery(
    string? Search = null,
    TournamentStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PagedResult<TournamentDto>>;

internal sealed class GetTournamentsHandler(ITournamentQueries queries)
    : IQueryHandler<GetTournamentsQuery, PagedResult<TournamentDto>>
{
    public async Task<Result<PagedResult<TournamentDto>>> Handle(GetTournamentsQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        return await queries.GetTournamentsAsync(query.Search, query.Status, pageNumber, pageSize, cancellationToken);
    }
}
