using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Domain.Entities;

namespace _7system.UnitTests;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_returns_null_for_blank_credentials()
    {
        var service = new AuthService(
            new FakeAuthRepository(),
            new FakePermissionRepository(),
            new FakeTokenService(),
            new FakePasswordVerifier { Result = true });

        Assert.Null(await service.LoginAsync(new LoginRequest { Id = "  ", Password = "pwd" }));
        Assert.Null(await service.LoginAsync(new LoginRequest { Id = "U001", Password = "  " }));
    }

    [Fact]
    public async Task LoginAsync_returns_null_when_user_does_not_exist()
    {
        var service = new AuthService(
            new FakeAuthRepository { User = null },
            new FakePermissionRepository(),
            new FakeTokenService(),
            new FakePasswordVerifier { Result = true });

        Assert.Null(await service.LoginAsync(new LoginRequest { Id = "U001", Password = "pwd" }));
    }

    [Fact]
    public async Task LoginAsync_returns_null_when_password_is_wrong()
    {
        var service = new AuthService(
            new FakeAuthRepository(),
            new FakePermissionRepository(),
            new FakeTokenService(),
            new FakePasswordVerifier { Result = false });

        Assert.Null(await service.LoginAsync(new LoginRequest { Id = "U001", Password = "wrong" }));
    }

    [Fact]
    public async Task LoginAsync_returns_token_and_user_on_success()
    {
        var tokenService = new FakeTokenService();
        var service = new AuthService(
            new FakeAuthRepository(),
            new FakePermissionRepository { PermissionCodes = ["device.view"] },
            tokenService,
            new FakePasswordVerifier { Result = true });

        var result = await service.LoginAsync(new LoginRequest { Id = "U001", Password = "pwd" });

        Assert.NotNull(result);
        Assert.Equal("U001", result!.UserId);
        Assert.Equal("token", result.AccessToken);
        Assert.Equal(["device.view"], tokenService.ReceivedPermissions);
    }

    [Fact]
    public async Task GetCurrentUserAsync_returns_null_when_user_does_not_exist()
    {
        var service = new AuthService(
            new FakeAuthRepository { User = null },
            new FakePermissionRepository(),
            new FakeTokenService(),
            new FakePasswordVerifier());

        Assert.Null(await service.GetCurrentUserAsync("U001"));
    }

    [Fact]
    public async Task GetCurrentUserAsync_maps_profile()
    {
        var service = new AuthService(
            new FakeAuthRepository(),
            new FakePermissionRepository(),
            new FakeTokenService(),
            new FakePasswordVerifier());

        var result = await service.GetCurrentUserAsync("U001");

        Assert.NotNull(result);
        Assert.Equal("U001", result!.UserId);
        Assert.Equal("DEV", result.IdDepartment);
    }

    private sealed class FakeAuthRepository : IAuthRepository
    {
        public DmUser? User { get; set; } = new()
        {
            Id = "U001",
            DisplayName = "Hải",
            DisplayNameVn = "Hải Nguyễn",
            IdDepartment = "DEV",
            SecondaryPassword = "hash"
        };

        public Task<DmUser?> GetByIdAsync(string id, CancellationToken cancellationToken = default) =>
            Task.FromResult(User);
    }

    private sealed class FakePermissionRepository : IPermissionRepository
    {
        public string[] PermissionCodes { get; set; } = [];

        public Task<IReadOnlyCollection<string>> GetUserPermissionCodesAsync(string userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<string>>(PermissionCodes);

        public Task<bool> HasPermissionAsync(string userId, string permissionCode, CancellationToken cancellationToken = default) =>
            Task.FromResult(PermissionCodes.Contains(permissionCode));
    }

    private sealed class FakeTokenService : ITokenService
    {
        public string[] ReceivedPermissions { get; private set; } = [];

        public Task<TokenResult> CreateTokenAsync(
            DmUser user,
            IReadOnlyCollection<string> permissions,
            CancellationToken cancellationToken = default)
        {
            ReceivedPermissions = permissions.ToArray();
            return Task.FromResult(new TokenResult("token", DateTime.UtcNow.AddHours(1)));
        }
    }

    private sealed class FakePasswordVerifier : IPasswordVerifier
    {
        public bool Result { get; set; }

        public bool Verify(string password, string storedPasswordHash) => Result;
    }
}
