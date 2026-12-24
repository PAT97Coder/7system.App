using System.Security.Claims;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace _7system.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (result is null)
            return Unauthorized(ApiResponse<LoginResponse>.Fail("Sai tài khoản hoặc mật khẩu."));

        return Ok(ApiResponse<LoginResponse>.Ok(result));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> Me(
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<UserProfileResponse>.Fail("Không xác định được userId."));

        var user = await _authService.GetCurrentUserAsync(userId, cancellationToken);
        if (user is null)
            return NotFound(ApiResponse<UserProfileResponse>.Fail("Không tìm thấy user."));

        return Ok(ApiResponse<UserProfileResponse>.Ok(user));
    }
}
