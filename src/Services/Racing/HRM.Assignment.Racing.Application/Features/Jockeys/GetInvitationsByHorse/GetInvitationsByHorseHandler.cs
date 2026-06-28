using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetInvitationsByHorse;

internal sealed class GetInvitationsByHorseHandler(
    IJockeyInvitationQueries invitationQueries,
    ICurrentUser currentUser) : IQueryHandler<GetInvitationsByHorseQuery, PagedResult<JockeyInvitationDto>>
{
    public async Task<Result<PagedResult<JockeyInvitationDto>>> Handle(
        GetInvitationsByHorseQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure<PagedResult<JockeyInvitationDto>>(Error.Unauthorized("Cần đăng nhập."));

        var result = await invitationQueries.GetInvitationsAsync(
            raceId: null,
            jockeyId: null,
            horseId: query.HorseId,
            ownerUserId: ownerUserId,
            status: query.Status,
            pageNumber: query.PageNumber,
            pageSize: query.PageSize,
            cancellationToken: cancellationToken);

        return Result.Success(result);
    }
}
