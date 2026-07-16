using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Common;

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
        _ when code.EndsWith("Forbidden") => StatusCodes.Status403Forbidden,
        _ when code.EndsWith("Conflict") => StatusCodes.Status409Conflict,
        _ when code.EndsWith("AlreadyRegistered") => StatusCodes.Status409Conflict,
        _ when code.EndsWith("AlreadyPublished") => StatusCodes.Status409Conflict,
        _ when code.EndsWith("Full") => StatusCodes.Status409Conflict,
        _ when code.EndsWith("RegistrationClosed") => StatusCodes.Status400BadRequest,
        _ when code.EndsWith("NotScheduled") => StatusCodes.Status400BadRequest,
        _ when code.EndsWith("WrongStatus") => StatusCodes.Status400BadRequest,
        _ when code.EndsWith("InvalidCredentials") => StatusCodes.Status401Unauthorized,
        _ when code.EndsWith("Unauthorized") => StatusCodes.Status401Unauthorized,
        _ when code.EndsWith("NotOwner") => StatusCodes.Status403Forbidden,
        _ when code.EndsWith("NotPublished") => StatusCodes.Status403Forbidden,
        _ when code.EndsWith("NotConfirmed") => StatusCodes.Status400BadRequest,
        _ when code.EndsWith("InvalidAmount") => StatusCodes.Status400BadRequest,
        _ when code.EndsWith("Validation") => StatusCodes.Status400BadRequest,
        _ => StatusCodes.Status400BadRequest
    };
}
