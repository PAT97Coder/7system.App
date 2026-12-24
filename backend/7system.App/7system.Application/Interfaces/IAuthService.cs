using _7system.Application.DTOs;

namespace _7system.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserProfileResponse?> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default);
}
