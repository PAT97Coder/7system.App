using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace _7system.Api.Controllers;

/// <summary>Cung cấp các endpoint xác thực để đăng nhập và lấy hồ sơ người dùng hiện tại.</summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Đăng nhập và cấp JWT access token.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (result is null)
            // Giữ thông báo lỗi thông tin đăng nhập chung để không tiết lộ giá trị nào không hợp lệ.
            return Unauthorized(ApiResponse<LoginResponse>.Fail("Sai tài khoản hoặc mật khẩu."));

        return Ok(ApiResponse<LoginResponse>.Success(result, "Đăng nhập thành công"));
    }

    /// <summary>Lấy thông tin người dùng hiện tại.</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> Me(
        CancellationToken cancellationToken)
    {
        // Hỗ trợ cả tên claim đã được ASP.NET ánh xạ và claim JWT `sub` gốc.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<UserProfileResponse>.Fail("Không xác định được userId."));

        var user = await _authService.GetCurrentUserAsync(userId, cancellationToken);
        if (user is null)
            return NotFound(ApiResponse<UserProfileResponse>.Fail("Không tìm thấy user."));

        return Ok(ApiResponse<UserProfileResponse>.Success(user, "Lấy thông tin tài khoản thành công"));
    }
}
