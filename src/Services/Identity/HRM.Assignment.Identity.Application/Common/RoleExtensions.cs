using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Common;

/// <summary>Helpers for turning the <see cref="Role"/> bitmask into names.</summary>
public static class RoleExtensions
{
    private static readonly Role[] AllRoles =
    {
        Role.Admin, Role.HorseOwner, Role.Jockey, Role.Spectator, Role.RaceReferee
    };

    /// <summary>The individual role names contained in a bitmask, e.g. 6 → [HorseOwner, Jockey].</summary>
    public static IReadOnlyList<string> ToNames(this Role roles) =>
        AllRoles.Where(r => (roles & r) == r).Select(r => r.ToString()).ToArray();

    /// <summary>Combines a list of roles into a single bitmask.</summary>
    public static Role Combine(this IEnumerable<Role> roles) =>
        roles.Aggregate(Role.None, (acc, r) => acc | r);
}
