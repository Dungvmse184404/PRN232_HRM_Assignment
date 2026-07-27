using System.Text.Json;
using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Prediction.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.API.Middleware;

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
        catch (DbUpdateConcurrencyException ex)
        {
            // Xảy ra khi 2 request cùng lúc sửa cùng 1 ví (optimistic concurrency token trên
            // SpectatorWallet, xem mục 9 PREDICTION_BETTING_PLAN.md). Yêu cầu client thử lại.
            logger.LogWarning(ex, "Concurrency conflict processing {Path}", context.Request.Path);
            await WriteAsync(context, StatusCodes.Status409Conflict,
                ApiResponse<object>.Fail("Ví của bạn vừa được cập nhật bởi 1 thao tác khác. Vui lòng thử lại."));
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
