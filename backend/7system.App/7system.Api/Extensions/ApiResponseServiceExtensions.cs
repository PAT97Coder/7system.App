using _7system.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace _7system.Api.Extensions;

public static class ApiResponseServiceExtensions
{
    public static IServiceCollection AddApiResponseHandling(this IServiceCollection services)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors
                                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                                    ? "Giá trị không hợp lệ"
                                    : error.ErrorMessage)
                                .ToArray());

                    return new BadRequestObjectResult(
                        ApiResponse<Dictionary<string, string[]>>.Fail(
                            "Dữ liệu đầu vào không hợp lệ",
                            errors));
                };
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            });

        return services;
    }
}
