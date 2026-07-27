using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Domain.Predictions;

/// <summary>
/// Admin-configured rules &amp; reward for predicting a race (FR-36).
/// RaceId is a cross-service ref to Racing; CreatedBy to Identity.
/// </summary>
public sealed class PredictionConfig : AggregateRoot<Guid>, ISoftDeletable
{
    public Guid RaceId { get; private set; }
    public string? Rules { get; private set; }
    public RewardType RewardType { get; private set; }
    public decimal? RewardValue { get; private set; }
    public DateTime? PredictionDeadline { get; private set; }
    /// <summary>Số điểm cược tối thiểu cho race này (FR-42). Null = không giới hạn.</summary>
    public decimal? MinStake { get; private set; }
    /// <summary>Số điểm cược tối đa cho race này (FR-42). Null = không giới hạn.</summary>
    public decimal? MaxStake { get; private set; }
    /// <summary>Tỷ lệ nhà cái giữ lại khi chia pool, vd 0.10 = 10% (FR-42).</summary>
    public decimal HouseCutPercent { get; private set; }
    public bool IsActive { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private PredictionConfig() { }

    private PredictionConfig(Guid id, Guid raceId, string? rules, RewardType rewardType,
        decimal? rewardValue, DateTime? predictionDeadline, decimal? minStake, decimal? maxStake,
        decimal houseCutPercent, Guid createdBy) : base(id)
    {
        RaceId = raceId;
        Rules = rules;
        RewardType = rewardType;
        RewardValue = rewardValue;
        PredictionDeadline = predictionDeadline;
        MinStake = minStake;
        MaxStake = maxStake;
        HouseCutPercent = houseCutPercent;
        IsActive = true;
        CreatedBy = createdBy;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static PredictionConfig Create(Guid raceId, string? rules, RewardType rewardType,
        decimal? rewardValue, DateTime? predictionDeadline, decimal? minStake, decimal? maxStake,
        decimal houseCutPercent, Guid createdBy) =>
        new(Guid.NewGuid(), raceId, rules, rewardType, rewardValue, predictionDeadline,
            minStake, maxStake, houseCutPercent, createdBy);

    public void Disable() => IsActive = false;
    public void Enable() => IsActive = true;
}
