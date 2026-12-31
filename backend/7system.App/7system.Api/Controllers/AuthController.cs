using _7system.Api.Authorization;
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
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;
    private const string AccessTokenCookieName = "access_token";

    public AuthController(
        IAuthService authService,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        _authService = authService;
        _environment = environment;
        _configuration = configuration;
    }

    /// <summary>Đăng nhập và cấp JWT access token.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (result is null)
            // Giữ thông báo lỗi thông tin đăng nhập chung để không tiết lộ giá trị nào không hợp lệ.
            return Unauthorized(ApiResponse<LoginResponse>.Fail("Sai tài khoản hoặc mật khẩu."));

        var expirationMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out var mins) && mins > 0
            ? mins
            : 60;

        Response.Cookies.Append(AccessTokenCookieName, result.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = !_environment.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = "/",
            MaxAge = TimeSpan.FromMinutes(expirationMinutes)
        });

        // Ẩn AccessToken khỏi JSON response để trình duyệt/JS không đọc được.
        var safeResult = result with { AccessToken = string.Empty };
        return Ok(ApiResponse<LoginResponse>.Success(safeResult, "Đăng nhập thành công"));
    }

    /// <summary>Đăng xuất và xóa HttpOnly cookie chứa JWT.</summary>
    [AllowAnonymous]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AccessTokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = !_environment.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });

        return Ok(ApiResponse<object?>.Success(null, "Đăng xuất thành công"));
    }

    /// <summary>Lấy thông tin người dùng hiện tại.</summary>   
    [ConventionAuthorize]
    [CrudPermission("profile")]
    [PermissionAction("view_own")]
    [HttpGet("me")]
    public async Task<IActionResult> Me(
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
