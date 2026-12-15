using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SimpleAuctions.DTOs;
using SimpleAuctions.IntegrationTests.Infrastructure;

namespace SimpleAuctions.IntegrationTests.Endpoints;

public class AuthEndpointsTests : DatabaseTestBase
{
    [Fact]
    public async Task Auth_ShouldRegisterLoginKeepSessionAndLogout()
    {
        // Arrange
        using SimpleAuctionsFactory factory = new(Database);
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new("https://localhost"),
                HandleCookies = true,
                AllowAutoRedirect = false
            });

        CreateUserDto registration = new("student1@email.com", "TestPassword123!");
        LoginDto login = new(registration.Email, registration.Password);

        // 1. Register the user
        using var registerResponse = await client.PostAsJsonAsync("/api/users", registration);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);
        var user = await registerResponse.Content.ReadFromJsonAsync<UserResponseDto>();
        Assert.NotNull(user);
        Assert.Equal(registration.Email, user.Email);

        // 2. Check that the user isn't logged in.
        using var beforeLogin = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, beforeLogin.StatusCode);

        // 3. Log in
        using var loginResponse = await client.PostAsJsonAsync("/api/auth/login", login);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.True(loginResponse.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.Contains(cookies, cookie => cookie.StartsWith("SimpleAuctions.Session="));

        // 4. Check that the session still exists.
        using var sessionResponse = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.OK, sessionResponse.StatusCode);
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(session.GetProperty("authenticated").GetBoolean());
        Assert.Equal(user.Id, session.GetProperty("user").GetProperty("id").GetInt32());

        // 5. Another client shouldn't be able to share the session.
        using var otherClient = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new("https://localhost"),
                HandleCookies = true,
                AllowAutoRedirect = false
            });
        using var otherSession = await otherClient.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, otherSession.StatusCode);

        // 6. Log out
        using var logoutResponse = await client.DeleteAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        // 7. Check that the session doesn't exist anymore.
        using var afterLogout = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }
}
