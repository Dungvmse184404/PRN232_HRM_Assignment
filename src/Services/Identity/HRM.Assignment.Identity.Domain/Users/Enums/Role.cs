namespace HRM.Assignment.Identity.Domain.Users.Enums;

/// <summary>
/// Roles a user can hold, stored as a bitmask in <c>users.roles</c>
/// (see ADR-0002). A user may hold several roles at once, e.g.
/// <c>HorseOwner | Jockey</c> = 6. There is no <c>None</c>-as-membership
/// concept; an account with no roles has value 0.
/// </summary>
[Flags]
public enum Role
{
    None = 0,
    Admin = 1,
    HorseOwner = 2,
    Jockey = 4,
    Spectator = 8,
    RaceReferee = 16
}
