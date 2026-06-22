namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;

/// <summary>
/// Published when an admin locks an account (FR-04). Subscribers disable
/// the user's data on their side.
/// </summary>
public sealed record UserLockedIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
}
