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
    IJockeyInvitationQueries invitationQueries,
    IHorseLookupClient horseLookup,
    ICurrentUser currentUser) : IQueryHandler<GetMyAssignedRacesQuery, PagedResult<JockeyInvitationDto>>
{
    public async Task<Result<PagedResult<JockeyInvitationDto>>> Handle(
        GetMyAssignedRacesQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure<PagedResult<JockeyInvitationDto>>(Error.Unauthorized("Cần đăng nhập."));

        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure<PagedResult<JockeyInvitationDto>>(JockeyErrors.NotFoundForCurrentUser);

        // "Được phân công" = lời mời đã Confirmed. Accept đi thẳng Pending -> Confirmed
        // (gộp FR-19+FR-20, xem RespondToInvitationHandler) nên không cần lọc thêm Accepted.
        var page = await invitationQueries.GetInvitationsAsync(
            raceId: null,
            jockeyId: jockey.Id,
            horseId: null,
            ownerUserId: null,
            status: InvitationStatus.Confirmed,
            pageNumber: query.PageNumber,
            pageSize: query.PageSize,
            cancellationToken: cancellationToken);

        if (page.Items.Count == 0)
            return Result.Success(page);

        // Enrich tên ngựa qua gRPC HorseLookup (best-effort, ADR-0006) - breed/màu/cân nặng/chiều
        // cao không có trong contract này, FE tự gọi GET /horse/horses/{id} riêng để lấy thêm.
        var horseIds = page.Items.Select(i => i.HorseId).Distinct().ToList();
        var horses = await horseLookup.GetHorsesByIdsAsync(horseIds, cancellationToken);
        var enriched = page.Items
            .Select(i => horses.TryGetValue(i.HorseId, out var h) ? i with { HorseName = h.Name } : i)
            .ToList();

        return Result.Success(PagedResult<JockeyInvitationDto>.Create(enriched, page.PageNumber, page.PageSize, page.TotalCount));
    }
}
