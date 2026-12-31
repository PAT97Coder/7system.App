using _7system.Api.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace _7system.UnitTests;

public sealed class PermissionConventionTests
{
    [Theory]
    [InlineData("GET", "device", "device.view")]
    [InlineData("POST", "device", "device.create")]
    [InlineData("PUT", "device", "device.update")]
    [InlineData("PATCH", "device", "device.update")]
    [InlineData("DELETE", "device", "device.delete")]
    public void Resolve_maps_crud_http_methods(string method, string resource, string expected)
    {
        var endpoint = CreateEndpoint(new CrudPermissionAttribute(resource));

        var result = PermissionConvention.TryResolve(endpoint, method, out var permission);

        Assert.True(result);
        Assert.Equal(expected, permission);
    }

    [Fact]
    public void Resolve_prefers_explicit_action()
    {
        var endpoint = CreateEndpoint(
            new CrudPermissionAttribute("group_member"),
            new PermissionActionAttribute("remove"));

        Assert.True(PermissionConvention.TryResolve(endpoint, "DELETE", out var permission));
        Assert.Equal("group_member.remove", permission);
    }

    [Fact]
    public void Resolve_fails_closed_without_resource()
    {
        var endpoint = CreateEndpoint();

        Assert.False(PermissionConvention.TryResolve(endpoint, "GET", out _));
    }

    private static Endpoint CreateEndpoint(params object[] metadata)
    {
        var endpointMetadata = new EndpointMetadataCollection(metadata);
        return new Endpoint(_ => Task.CompletedTask, endpointMetadata, "test");
    }

    private sealed class Endpoint(
        RequestDelegate requestDelegate,
        EndpointMetadataCollection metadata,
        string displayName) : Microsoft.AspNetCore.Http.Endpoint(requestDelegate, metadata, displayName);
}
