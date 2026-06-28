using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyInvitations;

internal sealed class GetMyInvitationsHandler(
    IJockeyRepository jockeys,
    IJockeyInvitationQueries invitationQueries,
    ICurrentUser currentUser) : IQueryHandler<GetMyInvitationsQuery, PagedResult<JockeyInvitationDto>>
{
    public async Task<Result<PagedResult<JockeyInvitationDto>>> Handle(
        GetMyInvitationsQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure<PagedResult<JockeyInvitationDto>>(Error.Unauthorized("Cần đăng nhập."));

        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure<PagedResult<JockeyInvitationDto>>(JockeyErrors.NotFoundForCurrentUser);

        var result = await invitationQueries.GetInvitationsAsync(
            raceId: null,
            jockeyId: jockey.Id,
            horseId: null,
            ownerUserId: null,
            status: query.Status,
            pageNumber: query.PageNumber,
            pageSize: query.PageSize,
            cancellationToken: cancellationToken);

        return Result.Success(result);
    }
}
