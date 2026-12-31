namespace _7system.Application.Common.Models;

public sealed class ApiResponse<T>
{
    public string Status { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    /// <summary>Mã định danh request để đối chiếu log server với lỗi người dùng thấy.</summary>
    public string? CorrelationId { get; init; }

    public static ApiResponse<T> Success(T? data, string message = "Success") => new()
    {
        Status = "success",
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string message, T? data = default, string? correlationId = null) => new()
    {
        Status = "fail",
        Message = message,
        Data = data,
        CorrelationId = correlationId
    };

    public static ApiResponse<T> Error(string message = "Internal server error", string? correlationId = null) => new()
    {
        Status = "error",
        Message = message,
        Data = default,
        CorrelationId = correlationId
    };
}
