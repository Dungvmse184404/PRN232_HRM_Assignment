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
    ICurrentUser currentUser,
    IHorseLookupClient horseLookup,
    IUserLookupClient userLookup) : IQueryHandler<GetHorseScheduleQuery, PagedResult<RaceEntryDto>>
{
    public async Task<Result<PagedResult<RaceEntryDto>>> Handle(GetHorseScheduleQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        // Scope theo role:
        // - Admin / RaceReferee: xem toàn bộ entries (phục vụ trang /admin/entries, giám sát).
        // - HorseOwner / các role khác: chỉ xem entries của chính mình.
        // Áp dụng cả khi có raceId (M1 cũ) lẫn không có raceId (#4 fix — Admin duyệt entries).
        var isAdminOrReferee = currentUser.IsInRole("Admin") || currentUser.IsInRole("RaceReferee");
        var ownerUserId = isAdminOrReferee ? null : currentUser.UserId;

        var page = await queries.GetEntriesAsync(
            raceId: query.RaceId,
            horseId: query.HorseId,
            ownerUserId: ownerUserId,
            jockeyId: null,
            status: query.Status,
            pageNumber: pageNumber,
            pageSize: pageSize,
            cancellationToken: cancellationToken);

        if (page.Items.Count == 0)
            return page;

        // Enrich with horse name + owner info via two batched gRPC calls (best-effort, ADR-0006).
        var horseIds = page.Items.Select(e => e.HorseId).Distinct().ToList();
        var ownerIds = page.Items.Select(e => e.OwnerUserId).Distinct().ToList();

        var horsesTask = horseLookup.GetHorsesByIdsAsync(horseIds, cancellationToken);
        var ownersTask = userLookup.GetUsersByIdsAsync(ownerIds, cancellationToken);
        await Task.WhenAll(horsesTask, ownersTask);
        var horses = horsesTask.Result;
        var owners = ownersTask.Result;

        if (horses.Count == 0 && owners.Count == 0)
            return page;

        var enriched = page.Items
            .Select(e =>
            {
                horses.TryGetValue(e.HorseId, out var horse);
                owners.TryGetValue(e.OwnerUserId, out var owner);
                return e with
                {
                    HorseName = horse?.Name,
                    OwnerEmail = owner?.Email,
                    OwnerFullName = owner?.FullName
                };
            })
            .ToList();

        return PagedResult<RaceEntryDto>.Create(enriched, page.PageNumber, page.PageSize, page.TotalCount);
    }
}
