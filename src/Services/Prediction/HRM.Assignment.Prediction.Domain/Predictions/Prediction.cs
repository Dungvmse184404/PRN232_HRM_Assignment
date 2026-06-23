using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Domain.Predictions;

/// <summary>
/// A spectator's pick of the winning horse for a race (FR-33/34). Race/Spectator/Horse
/// are cross-service refs (Racing/Identity/Horse).
/// </summary>
public sealed class Prediction : AggregateRoot<Guid>
{
    public Guid RaceId { get; private set; }
    public Guid SpectatorUserId { get; private set; }
    public Guid PredictedWinnerHorseId { get; private set; }
    public PredictionStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? LockedAtUtc { get; private set; }

    private Prediction() { }

    private Prediction(Guid id, Guid raceId, Guid spectatorUserId, Guid predictedWinnerHorseId) : base(id)
    {
        RaceId = raceId;
        SpectatorUserId = spectatorUserId;
        PredictedWinnerHorseId = predictedWinnerHorseId;
        Status = PredictionStatus.Submitted;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Prediction Submit(Guid raceId, Guid spectatorUserId, Guid predictedWinnerHorseId) =>
        new(Guid.NewGuid(), raceId, spectatorUserId, predictedWinnerHorseId);

    /// <summary>Locks the prediction when the race starts.</summary>
    public void Lock() => LockedAtUtc = DateTime.UtcNow;

    /// <summary>Grades the prediction once the result is published.</summary>
    public void Grade(bool correct) => Status = correct ? PredictionStatus.Correct : PredictionStatus.Wrong;
}
