using _7system.Application.Interfaces;
using _7system.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace _7system.Infrastructure.Repositories;

public sealed class PermissionRepository(AppDbContext context) : IPermissionRepository
{
    public async Task<IReadOnlyCollection<string>> GetUserPermissionCodesAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from userRole in context.DmUserRoles.AsNoTracking()
            join rolePermission in context.Dm319RolePermissions.AsNoTracking()
                on userRole.IdRole equals rolePermission.IdRole
            join permission in context.Dm319Permissions.AsNoTracking()
                on rolePermission.IdPermission equals permission.Id
            where userRole.IdUser == userId && permission.IsActive
            select permission.Code)
            .Distinct()
            .ToArrayAsync(cancellationToken);
    }

    public async Task<bool> HasPermissionAsync(
        string userId,
        string permissionCode,
        CancellationToken cancellationToken = default)
    {
        return await (
            from userRole in context.DmUserRoles.AsNoTracking()
            join rolePermission in context.Dm319RolePermissions.AsNoTracking()
                on userRole.IdRole equals rolePermission.IdRole
            join permission in context.Dm319Permissions.AsNoTracking()
                on rolePermission.IdPermission equals permission.Id
            where userRole.IdUser == userId
                && permission.IsActive
                && permission.Code == permissionCode
            select permission.Id)
            .AnyAsync(cancellationToken);
    }

}
