namespace HRM.Assignment.BuildingBlocks.Contracts.Common;

/// <summary>
/// Uniform envelope every service's API returns, so the gateway and
/// clients can parse responses the same way across services.
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static ApiResponse<T> Ok(T data, string? message = null)
        => new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> Fail(string message, IReadOnlyList<string>? errors = null)
        => new() { Success = false, Message = message, Errors = errors ?? Array.Empty<string>() };
}
