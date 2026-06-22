namespace HRM.Assignment.BuildingBlocks.Domain.Results;

/// <summary>
/// A machine-readable error: a stable <see cref="Code"/> plus a human message.
/// </summary>
public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string message) => new("General.NotFound", message);
    public static Error Validation(string message) => new("General.Validation", message);
    public static Error Conflict(string message) => new("General.Conflict", message);
    public static Error Unauthorized(string message) => new("General.Unauthorized", message);
}
