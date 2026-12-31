using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace _7system.Api.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class CrudPermissionAttribute(string resource) : Attribute
{
    public string Resource { get; } = resource;
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class PermissionActionAttribute(string action) : Attribute
{
    public string Action { get; } = action;
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class ConventionAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var endpoint = context.HttpContext.GetEndpoint();
        if (endpoint is null
            || !PermissionConvention.TryResolve(endpoint, context.HttpContext.Request.Method, out var permissionCode))
        {
            context.Result = new ForbidResult();
            return;
        }

        var userId = user.FindFirstValue("sub")
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            context.Result = new ForbidResult();
            return;
        }

        var repository = context.HttpContext.RequestServices.GetRequiredService<IPermissionRepository>();
        if (!await repository.HasPermissionAsync(userId, permissionCode, context.HttpContext.RequestAborted))
            context.Result = new ForbidResult();
    }
}
