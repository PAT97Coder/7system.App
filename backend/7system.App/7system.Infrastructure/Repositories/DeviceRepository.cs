using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.Interfaces;
using _7system.Domain.Entities;
using _7system.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace _7system.Infrastructure.Repositories;

public class DeviceRepository(
    AppDbContext context,
    ILogger<DeviceRepository> logger) : IDeviceRepository
{
    public async Task<PagedResult<Dt319Device>> GetAllAsync(
        int? idGroup,
        bool? isActive,
        string? search,
        PaginationRequest pagination,
        CancellationToken ct = default)
    {
        var query = context.Dt319Devices.AsNoTracking().AsQueryable();

        if (idGroup.HasValue)
            query = query.Where(d => d.IdGroup == idGroup.Value);

        if (isActive.HasValue)
            query = query.Where(d => d.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d =>
                d.DeviceCode.Contains(term) ||
                d.Name.Contains(term) ||
                (d.NameVn != null && d.NameVn.Contains(term)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.Id)
            .Skip((int)Math.Min(pagination.Skip(), int.MaxValue))
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Dt319Device>
        {
            Items = items,
            PageIndex = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }

    public Task<Dt319Device?> GetByIdAsync(long id, CancellationToken ct = default) =>
        context.Dt319Devices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task<Dt319Device?> GetTrackedByIdAsync(long id, CancellationToken ct = default) =>
        context.Dt319Devices.FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task<bool> ExistsByCodeAsync(string deviceCode, long? excludeId = null, CancellationToken ct = default) =>
        context.Dt319Devices.AnyAsync(
            d => d.DeviceCode == deviceCode && (!excludeId.HasValue || d.Id != excludeId.Value),
            ct);

    public Task<bool> UserExistsAsync(string userId, CancellationToken ct = default) =>
        context.DmUsers.AnyAsync(u => u.Id == userId, ct);

    public Task<bool> GroupExistsAsync(int groupId, CancellationToken ct = default) =>
        context.DmGroups.AnyAsync(group => group.Id == groupId, ct);

    public async Task<Dt319Device> AddAsync(Dt319Device device, CancellationToken ct = default)
    {
        try
        {
            context.Dt319Devices.Add(device);
            await context.SaveChangesAsync(ct);
            return device;
        }
        catch (DbUpdateException exception) when (DuplicateKeyDetector.IsDuplicateKey(exception))
        {
            LogDuplicateKey(exception, "create", device.DeviceCode);
            throw new ConflictException($"Mã thiết bị '{device.DeviceCode}' đã tồn tại.");
        }
    }

    public async Task UpdateAsync(Dt319Device device, CancellationToken ct = default)
    {
        try
        {
            context.Dt319Devices.Update(device);
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (DuplicateKeyDetector.IsDuplicateKey(exception))
        {
            LogDuplicateKey(exception, "update", device.DeviceCode);
            throw new ConflictException($"Mã thiết bị '{device.DeviceCode}' đã tồn tại.");
        }
    }

    private void LogDuplicateKey(Exception exception, string operation, string deviceCode) =>
        logger.LogWarning(
            exception,
            "Duplicate device code detected on {Operation}: {DeviceCode} (SQL error {SqlErrorNumber})",
            operation,
            deviceCode,
            DuplicateKeyDetector.GetSqlErrorNumber(exception));

    public async Task DeleteAsync(Dt319Device device, CancellationToken ct = default)
    {
        context.Dt319Devices.Remove(device);
        await context.SaveChangesAsync(ct);
    }
}
