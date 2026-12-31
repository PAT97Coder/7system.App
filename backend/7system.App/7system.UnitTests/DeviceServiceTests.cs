using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Domain.Entities;

namespace _7system.UnitTests;

public sealed class DeviceServiceTests
{
    [Fact]
    public async Task GetAllAsync_NormalizesPaginationAndMapsMetadata()
    {
        var repository = new FakeDeviceRepository
        {
            PagedResult = new PagedResult<Dt319Device>
            {
                Items = [new() { Id = 1, DeviceCode = "D-1", Name = "Device 1" }],
                PageIndex = 1,
                PageSize = 100,
                TotalCount = 101,
                TotalPages = 2
            }
        };

        var result = await new DeviceService(repository).GetAllAsync(
            null, null, null, new PaginationRequest { Page = 0, PageSize = 500 });

        Assert.Equal(1, repository.LastPagination?.Page);
        Assert.Equal(100, repository.LastPagination?.PageSize);
        Assert.Equal(2, result.TotalPages);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task CreateAsync_RejectsWhitespaceOnlyRequiredFields()
    {
        var service = new DeviceService(new FakeDeviceRepository());

        var exception = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(
            new CreateDeviceRequest { DeviceCode = "  ", Name = " Device " }));

        Assert.Contains("không được để trống", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithoutIsActive_PreservesExistingState()
    {
        var repository = new FakeDeviceRepository
        {
            Device = new Dt319Device
            {
                Id = 1,
                DeviceCode = "D-1",
                Name = "Old",
                IdGroup = 1,
                IsActive = false
            }
        };

        var result = await new DeviceService(repository).UpdateAsync(1, new UpdateDeviceRequest
        {
            DeviceCode = "D-1",
            Name = "Updated",
            IdGroup = 1
        });

        Assert.False(result!.IsActive);
    }

    [Fact]
    public async Task CreateAsync_RejectsNextInspectionBeforeLastInspection()
    {
        var service = new DeviceService(new FakeDeviceRepository());

        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(new CreateDeviceRequest
        {
            DeviceCode = "D-1",
            Name = "Device",
            LastInspectionDate = new DateOnly(2026, 6, 10),
            NextInspectionDate = new DateOnly(2026, 6, 9)
        }));
    }

    [Fact]
    public async Task GetByIdAsync_UsesReadOnlyLookup()
    {
        var repository = new FakeDeviceRepository
        {
            Device = new Dt319Device { Id = 1, DeviceCode = "D-1", Name = "Device", IdGroup = 1 }
        };

        await new DeviceService(repository).GetByIdAsync(1);

        Assert.Equal(1, repository.ReadOnlyLookupCount);
        Assert.Equal(0, repository.TrackedLookupCount);
    }

    [Fact]
    public async Task UpdateAsync_UsesTrackedLookup()
    {
        var repository = new FakeDeviceRepository
        {
            Device = new Dt319Device { Id = 1, DeviceCode = "D-1", Name = "Device", IdGroup = 1 }
        };

        await new DeviceService(repository).UpdateAsync(1, new UpdateDeviceRequest
        {
            DeviceCode = "D-1",
            Name = "Updated",
            IdGroup = 1
        });

        Assert.Equal(1, repository.TrackedLookupCount);
        Assert.Equal(0, repository.ReadOnlyLookupCount);
    }

    [Fact]
    public async Task DeleteAsync_UsesTrackedLookup()
    {
        var repository = new FakeDeviceRepository
        {
            Device = new Dt319Device { Id = 1, DeviceCode = "D-1", Name = "Device", IdGroup = 1 }
        };

        await new DeviceService(repository).DeleteAsync(1);

        Assert.Equal(1, repository.TrackedLookupCount);
        Assert.Equal(0, repository.ReadOnlyLookupCount);
    }

    [Fact]
    public async Task CreateAsync_RejectsUnknownGroup()
    {
        var repository = new FakeDeviceRepository { GroupExists = false };

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            new DeviceService(repository).CreateAsync(new CreateDeviceRequest
            {
                DeviceCode = "D-1",
                Name = "Device",
                IdGroup = 99
            }));

        Assert.Contains("Nhóm", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_RejectsUnknownGroup()
    {
        var repository = new FakeDeviceRepository
        {
            Device = new Dt319Device { Id = 1, DeviceCode = "D-1", Name = "Device", IdGroup = 1 },
            GroupExists = false
        };

        await Assert.ThrowsAsync<ValidationException>(() =>
            new DeviceService(repository).UpdateAsync(1, new UpdateDeviceRequest
            {
                DeviceCode = "D-1",
                Name = "Device",
                IdGroup = 99
            }));
    }

    private sealed class FakeDeviceRepository : IDeviceRepository
    {
        public Dt319Device? Device { get; set; }
        public PagedResult<Dt319Device> PagedResult { get; set; } = new();
        public PaginationRequest? LastPagination { get; private set; }
        public bool GroupExists { get; set; } = true;
        public int TrackedLookupCount { get; private set; }
        public int ReadOnlyLookupCount { get; private set; }

        public Task<PagedResult<Dt319Device>> GetAllAsync(int? idGroup, bool? isActive, string? search, PaginationRequest pagination, CancellationToken ct = default)
        {
            LastPagination = pagination;
            return Task.FromResult(PagedResult);
        }

        public Task<Dt319Device?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            ReadOnlyLookupCount++;
            return Task.FromResult(Device);
        }

        public Task<Dt319Device?> GetTrackedByIdAsync(long id, CancellationToken ct = default)
        {
            TrackedLookupCount++;
            return Task.FromResult(Device);
        }
        public Task<bool> ExistsByCodeAsync(string deviceCode, long? excludeId = null, CancellationToken ct = default) => Task.FromResult(false);
        public Task<bool> UserExistsAsync(string userId, CancellationToken ct = default) => Task.FromResult(true);
        public Task<bool> GroupExistsAsync(int groupId, CancellationToken ct = default) => Task.FromResult(GroupExists);
        public Task<Dt319Device> AddAsync(Dt319Device device, CancellationToken ct = default) => Task.FromResult(device);
        public Task UpdateAsync(Dt319Device device, CancellationToken ct = default) => Task.CompletedTask;
        public Task DeleteAsync(Dt319Device device, CancellationToken ct = default) => Task.CompletedTask;
    }
}
