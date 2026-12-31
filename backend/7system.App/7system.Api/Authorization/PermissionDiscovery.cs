using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Routing;

namespace _7system.Api.Authorization;

public sealed record DiscoveredPermission(string Code, string Module);

/// <summary>
/// Thu thập các quyền được khai báo trong metadata của endpoint.
/// Phần phát hiện giữ ở tầng API vì phụ thuộc vào routing của ASP.NET Core;
/// phần ghi xuống database do tầng Infrastructure đảm nhiệm.
/// </summary>
public sealed class PermissionDiscovery(EndpointDataSource endpointDataSource)
{
    public IReadOnlyCollection<PermissionDefinition> DiscoverAll() =>
        endpointDataSource.Endpoints
            .SelectMany(PermissionConvention.Discover)
            .Select(permission => new PermissionDefinition(permission.Code, permission.Module))
            .DistinctBy(permission => permission.Code, StringComparer.OrdinalIgnoreCase)
            .ToArray();
}
