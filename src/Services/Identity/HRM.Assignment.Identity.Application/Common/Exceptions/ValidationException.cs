namespace HRM.Assignment.Identity.Application.Common.Exceptions;

/// <summary>
/// Thrown by the validation pipeline when a request fails input validation.
/// The API layer translates it into a 400 response listing every message.
/// </summary>
public sealed class ValidationException : Exception
{
    public ValidationException(IReadOnlyList<string> errors)
        : base("Một hoặc nhiều lỗi xác thực đã xảy ra.")
        => Errors = errors;

    public IReadOnlyList<string> Errors { get; }
}
