namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;

/// <summary>
/// Base for events published across service boundaries (over the message
/// bus). Unlike a domain event, an integration event is part of a
/// service's public contract — keep it stable and versioned.
/// </summary>
public abstract record IntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}
