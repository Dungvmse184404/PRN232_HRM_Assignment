using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetAllJockeys;

internal sealed class GetAllJockeysHandler(
    IJockeyQueries jockeyQueries) : IQueryHandler<GetAllJockeysQuery, PagedResult<JockeyDto>>
{
    public async Task<Result<PagedResult<JockeyDto>>> Handle(
        GetAllJockeysQuery query, CancellationToken cancellationToken)
    {
        var result = await jockeyQueries.GetJockeysAsync(
            query.Search,
            query.Status,
            query.PageNumber,
            query.PageSize,
            cancellationToken);

        return Result.Success(result);
    }
}
