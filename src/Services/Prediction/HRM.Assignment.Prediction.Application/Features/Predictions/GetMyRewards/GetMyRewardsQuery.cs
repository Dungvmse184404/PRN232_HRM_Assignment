using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.GetMyRewards;

/// <summary>Spectator xem thông báo thưởng dự đoán (FR-35).</summary>
public sealed record GetMyRewardsQuery : IQuery<IReadOnlyList<PredictionRewardDto>>;

internal sealed class GetMyRewardsHandler(
    IPredictionRewardQueries queries,
    ICurrentUser currentUser) : IQueryHandler<GetMyRewardsQuery, IReadOnlyList<PredictionRewardDto>>
{
    public async Task<Result<IReadOnlyList<PredictionRewardDto>>> Handle(
        GetMyRewardsQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure<IReadOnlyList<PredictionRewardDto>>(Error.Unauthorized("Cần đăng nhập."));

        var rewards = await queries.GetMyRewardsAsync(spectatorUserId, cancellationToken);
        return Result.Success(rewards);
    }
}
