namespace HRM.Assignment.Identity.Domain.Users.Enums;

/// <summary>
/// Lifecycle status of an account. Accounts self-register and are
/// <see cref="Active"/> immediately (ADR-0003) — there is no Pending
/// state. Admin can only <see cref="Locked"/>/unlock (FR-04).
/// </summary>
public enum UserStatus : short
{
    Active = 0,
    Locked = 1
}
