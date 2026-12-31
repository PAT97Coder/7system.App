using _7system.Application.Interfaces;
using _7system.Domain.Entities;
using _7system.Infrastructure.Persistence;
using _7system.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace _7system.UnitTests;

public sealed class PermissionSynchronizerTests
{
    [Fact]
    public async Task SynchronizeAsync_InsertsDiscoveredPermissions()
    {
        await using var context = CreateContext();
        var synchronizer = new PermissionSynchronizer(context);

        await synchronizer.SynchronizeAsync(
        [
            new PermissionDefinition("device.view", "device"),
            new PermissionDefinition("device.create", "device")
        ]);

        var permissions = await context.Dm319Permissions.OrderBy(p => p.Code).ToListAsync();
        Assert.Equal(2, permissions.Count);
        Assert.All(permissions, permission => Assert.True(permission.IsActive));
        Assert.Equal("device", permissions[0].Module);
    }

    [Fact]
    public async Task SynchronizeAsync_SkipsAlreadyExistingCodes()
    {
        await using var context = CreateContext();
        context.Dm319Permissions.Add(new Dm319Permission
        {
            Code = "device.view",
            Name = "device.view",
            Module = "device",
            IsActive = true
        });
        await context.SaveChangesAsync();

        var synchronizer = new PermissionSynchronizer(context);

        await synchronizer.SynchronizeAsync([new PermissionDefinition("device.view", "device")]);

        Assert.Equal(1, await context.Dm319Permissions.CountAsync());
    }

    [Fact]
    public async Task SynchronizeAsync_DoesNothingWhenNoPermissionDiscovered()
    {
        await using var context = CreateContext();
        var synchronizer = new PermissionSynchronizer(context);

        await synchronizer.SynchronizeAsync([]);

        Assert.Equal(0, await context.Dm319Permissions.CountAsync());
    }

    private static AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
