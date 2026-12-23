using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace todo_devops_aspnet.integrationtest;

public class CorsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string UiOrigin = "http://localhost:4200";
    private const string AllowOriginHeader = "Access-Control-Allow-Origin";

    private readonly WebApplicationFactory<Program> _factory;

    public CorsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_FromUiOrigin_IsAllowed()
    {
        var response = await SendAsync("Development", HttpMethod.Get, UiOrigin);

        Assert.Equal(UiOrigin, Assert.Single(response.Headers.GetValues(AllowOriginHeader)));
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Preflight_FromUiOrigin_AllowsMethod(string method)
    {
        var response = await SendAsync("Development", HttpMethod.Options, UiOrigin, method);

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(UiOrigin, Assert.Single(response.Headers.GetValues(AllowOriginHeader)));
        Assert.Contains(method, string.Join(",", response.Headers.GetValues("Access-Control-Allow-Methods")));
    }

    [Theory]
    [InlineData("Development", "http://example.com")]
    [InlineData("Production", UiOrigin)]
    public async Task Get_FromUnlistedOrigin_HasNoCorsHeader(string environment, string origin)
    {
        var response = await SendAsync(environment, HttpMethod.Get, origin);

        Assert.False(response.Headers.Contains(AllowOriginHeader));
    }

    private async Task<HttpResponseMessage> SendAsync(
        string environment, HttpMethod method, string origin, string? preflightMethod = null)
    {
        using var client = _factory.WithWebHostBuilder(b => b.UseEnvironment(environment)).CreateClient();
        using var request = new HttpRequestMessage(method, "/api/to-do");
        request.Headers.Add("Origin", origin);
        if (preflightMethod is not null)
        {
            request.Headers.Add("Access-Control-Request-Method", preflightMethod);
            request.Headers.Add("Access-Control-Request-Headers", "content-type");
        }

        return await client.SendAsync(request);
    }
}
