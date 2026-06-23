using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Domain.Predictions;

/// <summary>
/// Reward granted for a correct prediction (FR-35). PredictionId is a local FK;
/// SpectatorUserId is a cross-service ref to Identity.
/// </summary>
public sealed class PredictionReward : AggregateRoot<Guid>
{
    public Guid PredictionId { get; private set; }
    public Guid SpectatorUserId { get; private set; }
    public RewardType RewardType { get; private set; }
    public decimal? Amount { get; private set; }
    public RewardStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private PredictionReward() { }

    private PredictionReward(Guid id, Guid predictionId, Guid spectatorUserId,
        RewardType rewardType, decimal? amount) : base(id)
    {
        PredictionId = predictionId;
        SpectatorUserId = spectatorUserId;
        RewardType = rewardType;
        Amount = amount;
        Status = RewardStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static PredictionReward Grant(Guid predictionId, Guid spectatorUserId,
        RewardType rewardType, decimal? amount) =>
        new(Guid.NewGuid(), predictionId, spectatorUserId, rewardType, amount);

    public void ChangeStatus(RewardStatus status) => Status = status;
}
