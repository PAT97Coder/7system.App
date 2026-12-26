using System.ComponentModel.DataAnnotations;

namespace _7system.Application.DTOs;

/// <summary>Thông tin đăng nhập được gửi đến endpoint login.</summary>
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
