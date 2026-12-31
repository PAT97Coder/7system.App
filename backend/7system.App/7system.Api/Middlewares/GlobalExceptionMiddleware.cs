using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using System.Diagnostics;

namespace _7system.Api.Middlewares;

/// <summary>
/// Chuyển các exception chưa được xử lý thành response API an toàn và thống nhất.
/// </summary>
public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    /// <summary>Header trả về client để đối chiếu log server với lỗi mà người dùng thấy.</summary>
    public const string CorrelationIdHeader = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Activity.Current?.Id ?? context.TraceIdentifier;
        context.Items[CorrelationIdHeader] = correlationId;

        try
        {
            await next(context);
        }
        catch (ValidationException validationException)
        {
            await WriteErrorAsync(
                context,
                StatusCodes.Status400BadRequest,
                validationException.Message,
                correlationId);
        }
        catch (ConflictException conflictException)
        {
            await WriteErrorAsync(
                context,
                StatusCodes.Status409Conflict,
                conflictException.Message,
                correlationId);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Unhandled exception for {Method} {Path} (CorrelationId {CorrelationId})",
                context.Request.Method,
                context.Request.Path,
                correlationId);

            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Đã xảy ra lỗi hệ thống, vui lòng thử lại sau",
                correlationId);
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        string message,
        string correlationId)
    {
        if (context.Response.HasStarted)
            throw new InvalidOperationException(
                "Response đã bắt đầu, không thể ghi lỗi vào response body.");

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        var response = statusCode == StatusCodes.Status500InternalServerError
            ? ApiResponse<object>.Error(message, correlationId)
            : ApiResponse<object>.Fail(message, correlationId: correlationId);

        await context.Response.WriteAsJsonAsync(response);
    }
}
