namespace HRM.Assignment.Racing.Application.Common.Exceptions;

public sealed class ValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationException(IReadOnlyList<string> errors)
        : base("Dữ liệu không hợp lệ.")
        => Errors = errors;
}
