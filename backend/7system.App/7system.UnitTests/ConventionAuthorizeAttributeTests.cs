using System.Security.Claims;
using _7system.Api.Authorization;
using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace _7system.UnitTests;

public sealed class ConventionAuthorizeAttributeTests
{
    [Fact]
    public async Task OnAuthorizationAsync_returns_unauthorized_for_anonymous_user()
    {
        var context = CreateContext(authenticated: false, hasPermission: false);

        await new ConventionAuthorizeAttribute().OnAuthorizationAsync(context);

        Assert.IsType<UnauthorizedResult>(context.Result);
    }

    [Fact]
    public async Task OnAuthorizationAsync_returns_forbid_when_permission_is_missing()
    {
        var context = CreateContext(authenticated: true, hasPermission: false);

        await new ConventionAuthorizeAttribute().OnAuthorizationAsync(context);

        Assert.IsType<ForbidResult>(context.Result);
    }

    [Fact]
    public async Task OnAuthorizationAsync_allows_user_with_permission()
    {
        var context = CreateContext(authenticated: true, hasPermission: true);

        await new ConventionAuthorizeAttribute().OnAuthorizationAsync(context);

        Assert.Null(context.Result);
    }

    [Fact]
    public async Task OnAuthorizationAsync_returns_forbid_when_endpoint_has_no_permission_metadata()
    {
        var context = CreateContext(authenticated: true, hasPermission: true, includeMetadata: false);

        await new ConventionAuthorizeAttribute().OnAuthorizationAsync(context);

        Assert.IsType<ForbidResult>(context.Result);
    }

    [Fact]
    public async Task OnAuthorizationAsync_returns_forbid_when_user_has_no_id_claim()
    {
        var context = CreateContext(authenticated: true, hasPermission: true, includeUserId: false);

        await new ConventionAuthorizeAttribute().OnAuthorizationAsync(context);

        Assert.IsType<ForbidResult>(context.Result);
    }

    private static AuthorizationFilterContext CreateContext(
        bool authenticated,
        bool hasPermission,
        bool includeMetadata = true,
        bool includeUserId = true)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = HttpMethods.Get;
        var claims = includeUserId ? new[] { new Claim("sub", "U001") } : Array.Empty<Claim>();
        httpContext.User = authenticated
            ? new ClaimsPrincipal(new ClaimsIdentity(claims, "test"))
            : new ClaimsPrincipal(new ClaimsIdentity());
        var metadata = includeMetadata
            ? new EndpointMetadataCollection(new CrudPermissionAttribute("device"))
            : new EndpointMetadataCollection();
        httpContext.SetEndpoint(new Endpoint(_ => Task.CompletedTask, metadata, "test"));
        httpContext.RequestServices = new ServiceCollection()
            .AddSingleton<IPermissionRepository>(new StubPermissionRepository(hasPermission))
            .BuildServiceProvider();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        return new AuthorizationFilterContext(actionContext, []);
    }

    private sealed class StubPermissionRepository(bool hasPermission) : IPermissionRepository
    {
        public Task<IReadOnlyCollection<string>> GetUserPermissionCodesAsync(string userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<string>>([]);

        public Task<bool> HasPermissionAsync(string userId, string permissionCode, CancellationToken cancellationToken = default) =>
            Task.FromResult(hasPermission);
    }
}
