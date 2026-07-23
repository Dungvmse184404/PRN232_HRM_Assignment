using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyJockeyProfile;

internal sealed class GetMyJockeyProfileHandler(
    IJockeyQueries jockeys,
    ICurrentUser currentUser) : IQueryHandler<GetMyJockeyProfileQuery, JockeyDto>
{
    public async Task<Result<JockeyDto>> Handle(GetMyJockeyProfileQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure<JockeyDto>(Error.Unauthorized("Chưa đăng nhập."));

        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure<JockeyDto>(JockeyErrors.NotFoundForCurrentUser);

        return jockey;
    }
}
