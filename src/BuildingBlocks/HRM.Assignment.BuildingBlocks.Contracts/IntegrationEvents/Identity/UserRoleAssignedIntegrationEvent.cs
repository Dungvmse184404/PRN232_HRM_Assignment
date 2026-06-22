namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;

/// <summary>
/// Published when an admin changes a user's roles (FR-05). <see cref="Roles"/>
/// is the full resulting bitmask so Racing can react to a newly granted
/// Jockey/Referee role.
/// </summary>
public sealed record UserRoleAssignedIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public int Roles { get; init; }
}
