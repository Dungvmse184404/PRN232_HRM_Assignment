namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Horse;

/// <summary>
/// Published when a horse is soft-deleted. Racing cascades is_active=false
/// to the related race_entries / results / invitations.
/// </summary>
public sealed record HorseDeletedIntegrationEvent : IntegrationEvent
{
    public Guid HorseId { get; init; }
    public Guid OwnerUserId { get; init; }
}
