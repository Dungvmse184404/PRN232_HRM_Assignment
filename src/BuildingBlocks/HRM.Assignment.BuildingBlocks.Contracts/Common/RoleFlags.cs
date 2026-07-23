namespace HRM.Assignment.BuildingBlocks.Contracts.Common;

/// <summary>
/// Mirrors the role bitmask that Identity stores in <c>users.roles</c> and
/// publishes as <c>int</c> on integration events (see ADR-0002 and
/// <c>UserRegisteredIntegrationEvent</c> / <c>UserRoleAssignedIntegrationEvent</c>).
/// Consuming services should test bits via this enum instead of hard-coded
/// numeric literals so a future change to the bitmask can't silently break
/// a consumer. The source of truth for the values themselves remains
/// <c>HRM.Assignment.Identity.Domain.Users.Enums.Role</c> - keep both in sync.
/// </summary>
[Flags]
public enum RoleFlags
{
    None = 0,
    Admin = 1,
    HorseOwner = 2,
    Jockey = 4,
    Spectator = 8,
    RaceReferee = 16
}
