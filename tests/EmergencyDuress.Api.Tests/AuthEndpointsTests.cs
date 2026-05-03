using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EmergencyDuress.Api.Tests;

public class AuthEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Is_Public()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AdminData_Requires_Authentication()
    {
        var response = await _client.GetAsync("/api/admin/data");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

public class AuthRoleTests : IClassFixture<AuthTestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthRoleTests(AuthTestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task AdminData_Forbids_NonAdmin()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/data");
        request.Headers.Add("X-Test-Role", "user");

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminData_Allows_Admin()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/data");
        request.Headers.Add("X-Test-Role", "admin");

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
