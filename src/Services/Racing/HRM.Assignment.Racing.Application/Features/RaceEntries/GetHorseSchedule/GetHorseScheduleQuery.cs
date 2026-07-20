using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.GetHorseSchedule;

public sealed record GetHorseScheduleQuery(
    Guid? RaceId = null,
    Guid? HorseId = null,
    EntryStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PagedResult<RaceEntryDto>>;

internal sealed class GetHorseScheduleHandler(
    IRaceEntryQueries queries,
    ICurrentUser currentUser) : IQueryHandler<GetHorseScheduleQuery, PagedResult<RaceEntryDto>>
{
    public async Task<Result<PagedResult<RaceEntryDto>>> Handle(GetHorseScheduleQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        // When filtering by raceId, return entries for that race (any user).
        // Otherwise keep FR-14 behavior: scope to the current owner.
        var ownerUserId = query.RaceId.HasValue ? null : currentUser.UserId;

        return await queries.GetEntriesAsync(
            raceId: query.RaceId,
            horseId: query.HorseId,
            ownerUserId: ownerUserId,
            jockeyId: null,
            status: query.Status,
            pageNumber: pageNumber,
            pageSize: pageSize,
            cancellationToken: cancellationToken);
    }
}
