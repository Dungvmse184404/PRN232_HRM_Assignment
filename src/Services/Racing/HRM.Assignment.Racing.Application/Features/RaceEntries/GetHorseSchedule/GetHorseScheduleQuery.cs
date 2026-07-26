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
    IUserLookupClient userLookup,
    IJockeyRepository jockeys) : IQueryHandler<GetHorseScheduleQuery, PagedResult<RaceEntryDto>>
{
    public async Task<Result<PagedResult<RaceEntryDto>>> Handle(GetHorseScheduleQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        // When filtering by raceId, return entries for that race (any user).
        // Otherwise keep FR-14 behavior: scope to the current owner.
        var ownerUserId = query.RaceId.HasValue ? null : currentUser.UserId;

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

        // Enrich horse name + owner info via gRPC (Horse/Identity), jockey name from the local Jockeys
        // table - RaceEntry.JockeyId is the Jockey aggregate Id, NOT an Identity user id (best-effort, ADR-0006).
        var horseIds = page.Items.Select(e => e.HorseId).Distinct().ToList();
        var ownerIds = page.Items.Select(e => e.OwnerUserId).Distinct().ToList();
        var jockeyIds = page.Items.Where(e => e.JockeyId.HasValue).Select(e => e.JockeyId!.Value).Distinct().ToList();

        var horsesTask = horseLookup.GetHorsesByIdsAsync(horseIds, cancellationToken);
        var ownersTask = userLookup.GetUsersByIdsAsync(ownerIds, cancellationToken);
        var jockeyNamesTask = jockeys.GetNamesByIdsAsync(jockeyIds, cancellationToken);
        await Task.WhenAll(horsesTask, ownersTask, jockeyNamesTask);
        var horses = horsesTask.Result;
        var owners = ownersTask.Result;
        var jockeyNames = jockeyNamesTask.Result;

        if (horses.Count == 0 && owners.Count == 0 && jockeyNames.Count == 0)
            return page;

        var enriched = page.Items
            .Select(e =>
            {
                horses.TryGetValue(e.HorseId, out var horse);
                owners.TryGetValue(e.OwnerUserId, out var owner);
                string? jockeyName = e.JockeyId.HasValue && jockeyNames.TryGetValue(e.JockeyId.Value, out var jn) ? jn : null;
                return e with
                {
                    HorseName = horse?.Name,
                    OwnerEmail = owner?.Email,
                    OwnerFullName = owner?.FullName,
                    JockeyName = jockeyName
                };
            })
            .ToList();

        return PagedResult<RaceEntryDto>.Create(enriched, page.PageNumber, page.PageSize, page.TotalCount);
    }
}
