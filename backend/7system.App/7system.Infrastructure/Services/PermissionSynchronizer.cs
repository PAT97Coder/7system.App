using _7system.Application.Interfaces;
using _7system.Domain.Entities;
using _7system.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace _7system.Infrastructure.Services;

/// <summary>
/// Đồng bộ quyền vào bảng dm319_Permission. Thực thi từng quyền một và bỏ qua
/// bản ghi đã tồn tại để an toàn khi nhiều instance khởi động đồng thời.
/// </summary>
public sealed class PermissionSynchronizer(AppDbContext context) : IPermissionSynchronizer
{
    public async Task SynchronizeAsync(
        IReadOnlyCollection<PermissionDefinition> permissions,
        CancellationToken cancellationToken = default)
    {
        if (permissions.Count == 0)
            return;

        var discovered = permissions
            .Where(permission => !string.IsNullOrWhiteSpace(permission.Code))
            .DistinctBy(permission => permission.Code, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (discovered.Length == 0)
            return;

        var codes = discovered.Select(permission => permission.Code).ToArray();
        var existingCodes = await context.Dm319Permissions
            .Where(permission => codes.Contains(permission.Code))
            .Select(permission => permission.Code)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var permission in discovered.Where(permission => !existingCodes.Contains(permission.Code)))
        {
            var entity = new Dm319Permission
            {
                Code = permission.Code,
                Name = permission.Code,
                Module = permission.Module,
                Description = $"Automatically discovered permission: {permission.Code}",
                IsActive = true
            };

            context.Dm319Permissions.Add(entity);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (DuplicateKeyDetector.IsDuplicateKey(exception))
            {
                // Instance khác đã tạo bản ghi trước: bỏ qua để đồng bộ vẫn idempotent.
                context.Entry(entity).State = EntityState.Detached;
            }
        }
    }
}
