namespace _7system.Application.Common.Models;

public sealed class ApiResponse<T>
{
    public string Status { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    public static ApiResponse<T> Success(T? data, string message = "Success") => new()
    {
        Status = "success",
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string message, T? data = default) => new()
    {
        Status = "fail",
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Error(string message = "Internal server error") => new()
    {
        Status = "error",
        Message = message,
        Data = default
    };
}
