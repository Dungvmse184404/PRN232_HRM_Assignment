namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Horse;

/// <summary>
/// Published when a horse profile is created. Racing caches the horse name
/// so owners can register the horse for races.
/// </summary>
public sealed record HorseRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid HorseId { get; init; }
    public Guid OwnerUserId { get; init; }
    public string Name { get; init; } = default!;
}
