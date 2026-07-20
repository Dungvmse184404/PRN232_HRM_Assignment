using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Racing.Domain.Races.Events;

/// <summary>
/// Raised when an Admin publishes a race's final results (FR-29).
/// Infrastructure turns this into a <c>RaceResultPublishedIntegrationEvent</c>
/// so the Prediction service can grade spectators' picks (FR-35).
/// </summary>
public sealed record RaceResultPublishedDomainEvent(
    Guid RaceId,
    Guid WinnerHorseId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
