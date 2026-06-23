namespace HRM.Assignment.Horse.Application.Common.Abstractions;

/// <summary>
/// The authenticated caller, read from the JWT by the API layer. Horses
/// belong to the user that created them, so handlers use this to set and
/// check ownership (FR-06/07).
/// </summary>
public interface ICurrentUser
{
    /// <summary>The user id (JWT <c>sub</c>); null when unauthenticated.</summary>
    Guid? UserId { get; }

    bool IsInRole(string role);
}
