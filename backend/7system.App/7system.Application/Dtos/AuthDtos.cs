using System.ComponentModel.DataAnnotations;

namespace _7system.Application.DTOs;

public sealed record LoginRequest
{
    [Required]
    public string Id { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string UserId,
    string? DisplayName
);

public sealed record UserProfileResponse(
    string UserId,
    string? IdDepartment,
    string? DisplayName,
    string? DisplayNameVn
);

public sealed record ApiResponse<T>(bool Success, T? Data, string? Message)
{
    public static ApiResponse<T> Ok(T data) => new(true, data, null);

    public static ApiResponse<T> Fail(string message) => new(false, default, message);
}
