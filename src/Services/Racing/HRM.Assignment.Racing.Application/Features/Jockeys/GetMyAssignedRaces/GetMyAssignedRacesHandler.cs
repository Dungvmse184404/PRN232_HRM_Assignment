using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyAssignedRaces;

internal sealed class GetMyAssignedRacesHandler(
    IJockeyRepository jockeys,
    IRaceEntryQueries entryQueries,
    ICurrentUser currentUser) : IQueryHandler<GetMyAssignedRacesQuery, PagedResult<RaceEntryDto>>
{
    public async Task<Result<PagedResult<RaceEntryDto>>> Handle(
        GetMyAssignedRacesQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure<PagedResult<RaceEntryDto>>(Error.Unauthorized("Cần đăng nhập."));

        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure<PagedResult<RaceEntryDto>>(JockeyErrors.NotFoundForCurrentUser);

        // Lấy tất cả race entries mà jockey được gán vào (đã Confirmed)
        var result = await entryQueries.GetEntriesAsync(
            raceId: null,
            horseId: null,
            ownerUserId: null,
            jockeyId: jockey.Id,
            status: null,
            pageNumber: query.PageNumber,
            pageSize: query.PageSize,
            cancellationToken: cancellationToken);

        return Result.Success(result);
    }
}
