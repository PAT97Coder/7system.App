using _7system.Api.Middlewares;
using _7system.Application.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;

namespace _7system.UnitTests;

public sealed class GlobalExceptionMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_maps_validation_exception_to_400()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => throw new ValidationException("Dữ liệu không hợp lệ"));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        var body = await ReadBodyAsync(context);
        Assert.Equal("fail", body.Status);
        Assert.Equal("Dữ liệu không hợp lệ", body.Message);
    }

    [Fact]
    public async Task InvokeAsync_maps_conflict_exception_to_409()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => throw new ConflictException("Đã tồn tại"));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        var body = await ReadBodyAsync(context);
        Assert.Equal("fail", body.Status);
    }

    [Fact]
    public async Task InvokeAsync_maps_unhandled_exception_to_500_without_details()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => throw new InvalidOperationException("secret internal detail"));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        var body = await ReadBodyAsync(context);
        Assert.Equal("error", body.Status);
        Assert.DoesNotContain("secret internal detail", body.Message);
    }

    [Fact]
    public async Task InvokeAsync_includes_correlation_id_in_header_and_body()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => throw new InvalidOperationException("boom"));

        await middleware.InvokeAsync(context);

        Assert.True(context.Response.Headers.ContainsKey(GlobalExceptionMiddleware.CorrelationIdHeader));
        var correlationId = context.Response.Headers[GlobalExceptionMiddleware.CorrelationIdHeader].ToString();
        Assert.False(string.IsNullOrWhiteSpace(correlationId));

        var body = await ReadBodyAsync(context);
        Assert.Equal(correlationId, body.CorrelationId);
    }

    [Fact]
    public async Task InvokeAsync_passes_through_when_no_exception()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => Task.CompletedTask);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    private static GlobalExceptionMiddleware CreateMiddleware(RequestDelegate next) =>
        new(next, NullLogger<GlobalExceptionMiddleware>.Instance);

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<ApiResponseBody> ReadBodyAsync(HttpContext context)
    {
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(context.Response.Body);
        var json = await reader.ReadToEndAsync();
        return JsonSerializer.Deserialize<ApiResponseBody>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        })!;
    }

    private sealed record ApiResponseBody(string Status, string Message, string? CorrelationId);
}
