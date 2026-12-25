using _7system.Application.Common.Models;
using System.Threading.RateLimiting;

namespace _7system.Api.Middlewares;

/// <summary>Đăng ký các policy giới hạn tần suất request được API sử dụng.</summary>
public static class RateLimitingExtensions
{
    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/json";

                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(
                        "Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau"),
                    cancellationToken);
            };

            options.AddPolicy("login", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        // Giới hạn số lần đăng nhập lặp lại của mỗi client và không xếp hàng request vượt giới hạn.
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(15),
                        QueueLimit = 0
                    }));
        });

        return services;
    }
}
