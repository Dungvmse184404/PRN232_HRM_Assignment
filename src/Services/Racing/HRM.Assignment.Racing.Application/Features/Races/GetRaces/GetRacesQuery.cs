using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Races.GetRaces;

public sealed record GetRacesQuery(
    Guid? TournamentId = null,
    string? Search = null,
    RaceStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PagedResult<RaceDto>>;

internal sealed class GetRacesHandler(IRaceQueries queries)
    : IQueryHandler<GetRacesQuery, PagedResult<RaceDto>>
{
    public async Task<Result<PagedResult<RaceDto>>> Handle(GetRacesQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        return await queries.GetRacesAsync(query.TournamentId, query.Search, query.Status, pageNumber, pageSize, cancellationToken);
    }
}
