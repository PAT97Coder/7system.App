using Microsoft.AspNetCore.Http;

namespace _7system.Api.Authorization;

public static class PermissionConvention
{
    private static readonly IReadOnlyDictionary<string, string> CrudActions =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [HttpMethods.Get] = "view",
            [HttpMethods.Post] = "create",
            [HttpMethods.Put] = "update",
            [HttpMethods.Patch] = "update",
            [HttpMethods.Delete] = "delete"
        };

    public static IReadOnlyCollection<DiscoveredPermission> Discover(Endpoint endpoint)
    {
        var methods = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods
            ?? Array.Empty<string>();
        var permissions = methods
            .Where(method => TryResolve(endpoint, method, out _))
            .Select(method =>
            {
                TryResolve(endpoint, method, out var code);
                var separator = code.IndexOf('.');
                var module = separator > 0 ? code[..separator] : code;
                return new DiscoveredPermission(code, module);
            })
            .DistinctBy(permission => permission.Code, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return permissions;
    }

    public static bool TryResolve(
        Endpoint endpoint,
        string httpMethod,
        out string permissionCode)
    {
        permissionCode = string.Empty;
        var resource = endpoint.Metadata.GetMetadata<CrudPermissionAttribute>()?.Resource;
        if (string.IsNullOrWhiteSpace(resource))
            return false;

        var action = endpoint.Metadata.GetMetadata<PermissionActionAttribute>()?.Action;
        if (string.IsNullOrWhiteSpace(action)
            && !CrudActions.TryGetValue(httpMethod, out action))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(action))
            return false;

        permissionCode = $"{resource.Trim()}.{action.Trim()}";
        return true;
    }
}
