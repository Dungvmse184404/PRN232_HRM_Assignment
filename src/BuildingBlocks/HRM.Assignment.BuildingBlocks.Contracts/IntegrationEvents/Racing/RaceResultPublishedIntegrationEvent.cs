namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Racing;

/// <summary>
/// Published when an admin publishes a race's final results (FR-29).
/// The Prediction service consumes this to grade spectators' picks (FR-35):
/// a prediction is Correct when its PredictedWinnerHorseId == <see cref="WinnerHorseId"/>.
/// </summary>
public sealed record RaceResultPublishedIntegrationEvent : IntegrationEvent
{
    public Guid RaceId { get; init; }
    public Guid WinnerHorseId { get; init; }
}
