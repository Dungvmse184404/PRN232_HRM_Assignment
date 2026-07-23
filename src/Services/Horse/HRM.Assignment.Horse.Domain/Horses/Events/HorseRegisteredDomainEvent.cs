using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Horse.Domain.Horses.Events;

/// <summary>
/// Raised when a horse profile is created (no approval - ADR-0003).
/// Infrastructure turns this into a <c>HorseRegisteredIntegrationEvent</c>
/// so Racing can cache the horse name for race registration.
/// </summary>
public sealed record HorseRegisteredDomainEvent(
    Guid HorseId,
    Guid OwnerUserId,
    string Name) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
