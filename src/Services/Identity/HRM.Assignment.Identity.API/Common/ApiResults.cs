using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Identity.API.Common;

/// <summary>
/// Maps a domain <see cref="Result"/> onto an HTTP response wrapped in the
/// shared <see cref="ApiResponse{T}"/> envelope, choosing the status code
/// from the error's stable code.
/// </summary>
public static class ApiResults
{
    public static IActionResult ToActionResult<T>(this Result<T> result, string? successMessage = null) =>
        result.IsSuccess
            ? new OkObjectResult(ApiResponse<T>.Ok(result.Value, successMessage))
            : Problem<T>(result.Error);

    public static IActionResult ToActionResult(this Result result, string? successMessage = null) =>
        result.IsSuccess
            ? new OkObjectResult(ApiResponse<object>.Ok(default!, successMessage))
            : Problem<object>(result.Error);

    private static IActionResult Problem<T>(Error error)
    {
        var status = StatusFor(error.Code);
        var body = ApiResponse<T>.Fail(error.Message, new[] { error.Code });
        return new ObjectResult(body) { StatusCode = status };
    }

    private static int StatusFor(string code) => code switch
    {
        _ when code.EndsWith("NotFound") => StatusCodes.Status404NotFound,
        _ when code.EndsWith("EmailAlreadyUsed") => StatusCodes.Status409Conflict,
        _ when code.EndsWith("Conflict") => StatusCodes.Status409Conflict,
        _ when code.EndsWith("AccountLocked") => StatusCodes.Status403Forbidden,
        _ when code.EndsWith("InvalidCredentials") => StatusCodes.Status401Unauthorized,
        _ when code.EndsWith("InvalidRefreshToken") => StatusCodes.Status401Unauthorized,
        _ when code.EndsWith("Unauthorized") => StatusCodes.Status401Unauthorized,
        _ when code.EndsWith("Validation") => StatusCodes.Status400BadRequest,
        _ => StatusCodes.Status400BadRequest
    };
}
