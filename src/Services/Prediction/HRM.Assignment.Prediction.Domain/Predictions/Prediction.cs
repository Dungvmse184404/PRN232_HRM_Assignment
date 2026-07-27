using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Domain.Predictions;

/// <summary>
/// A spectator's pick of the winning horse for a race, backed by a points stake (FR-33/34/38).
/// Race/Spectator/Horse are cross-service refs (Racing/Identity/Horse).
/// </summary>
public sealed class Prediction : AggregateRoot<Guid>
{
    public Guid RaceId { get; private set; }
    public Guid SpectatorUserId { get; private set; }
    public Guid PredictedWinnerHorseId { get; private set; }
    public decimal StakeAmount { get; private set; }
    public decimal? PayoutAmount { get; private set; }
    public PredictionStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? LockedAtUtc { get; private set; }

    private Prediction() { }

    private Prediction(Guid id, Guid raceId, Guid spectatorUserId, Guid predictedWinnerHorseId, decimal stakeAmount) : base(id)
    {
        RaceId = raceId;
        SpectatorUserId = spectatorUserId;
        PredictedWinnerHorseId = predictedWinnerHorseId;
        StakeAmount = stakeAmount;
        Status = PredictionStatus.Submitted;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Prediction Submit(Guid raceId, Guid spectatorUserId, Guid predictedWinnerHorseId, decimal stakeAmount) =>
        new(Guid.NewGuid(), raceId, spectatorUserId, predictedWinnerHorseId, stakeAmount);

    /// <summary>Locks the prediction when the race starts.</summary>
    public void Lock() => LockedAtUtc = DateTime.UtcNow;

    /// <summary>Grades the prediction once the result is published (parimutuel payout, FR-40).</summary>
    public void Grade(bool correct, decimal payoutAmount)
    {
        Status = correct ? PredictionStatus.Correct : PredictionStatus.Wrong;
        PayoutAmount = payoutAmount;
    }

    /// <summary>Hoàn tiền cược: không ai đoán đúng, hoặc race bị hủy sau khi đã có cược.</summary>
    public void Refund()
    {
        Status = PredictionStatus.Refunded;
        PayoutAmount = StakeAmount;
    }
}
