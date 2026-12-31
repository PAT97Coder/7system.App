using _7system.Application.DTOs;
using _7system.Application.Interfaces;

namespace _7system.Application.Services;

public sealed class AuthService(
    IAuthRepository authRepository,
    IPermissionRepository permissionRepository,
    ITokenService tokenService,
    IPasswordVerifier passwordVerifier) : IAuthService
{
    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Id) || string.IsNullOrWhiteSpace(request.Password))
            return null;

        var user = await authRepository.GetByIdAsync(request.Id.Trim(), cancellationToken);
        if (user is null || string.IsNullOrWhiteSpace(user.SecondaryPassword))
            return null;

        if (!passwordVerifier.Verify(request.Password, user.SecondaryPassword))
            return null;

        var permissions = await permissionRepository.GetUserPermissionCodesAsync(user.Id, cancellationToken);
        var tokenResult = await tokenService.CreateTokenAsync(user, permissions, cancellationToken);

        return new LoginResponse(
            tokenResult.AccessToken,
            tokenResult.ExpiresAtUtc,
            user.Id,
            user.DisplayName);
    }

    public async Task<UserProfileResponse?> GetCurrentUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await authRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return null;

        return new UserProfileResponse(
            user.Id,
            user.IdDepartment,
            user.DisplayName,
            user.DisplayNameVn);
    }
}
