using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.MarkRewardNotified;

internal sealed class MarkRewardNotifiedHandler(
    IPredictionRewardRepository rewards,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<MarkRewardNotifiedCommand>
{
    public async Task<Result> Handle(MarkRewardNotifiedCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure(Error.Unauthorized("Cần đăng nhập."));

        var reward = await rewards.GetByIdAndSpectatorAsync(command.RewardId, spectatorUserId, cancellationToken);
        if (reward is null)
            return Result.Failure(PredictionErrors.RewardNotFound(command.RewardId));

        if (reward.Status == RewardStatus.Pending)
        {
            reward.ChangeStatus(RewardStatus.Notified);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
