using System.Text.Json;
using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Identity.Application.Common.Exceptions;

namespace HRM.Assignment.Identity.API.Middleware;

/// <summary>
/// Converts unhandled exceptions into the shared <see cref="ApiResponse{T}"/>
/// envelope: validation failures become 400 (listing every message), the
/// rest become a 500 without leaking internals.
/// </summary>
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest,
                ApiResponse<object>.Fail("Dữ liệu không hợp lệ.", ex.Errors));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception processing {Path}", context.Request.Path);
            await WriteAsync(context, StatusCodes.Status500InternalServerError,
                ApiResponse<object>.Fail("Đã xảy ra lỗi không mong muốn."));
        }
    }

    private static async Task WriteAsync(HttpContext context, int statusCode, object body)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }
}
