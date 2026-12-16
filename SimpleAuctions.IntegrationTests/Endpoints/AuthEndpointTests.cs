using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SimpleAuctions.DTOs;
using SimpleAuctions.IntegrationTests.Infrastructure;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.IntegrationTests.Endpoints;

public class AuthEndpointsTests : DatabaseTestBase
{
    // Register a user, login, logout.
    // Check login before, during and after user is logged in.
    // Check login from a different client.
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

    [Fact]
    public async Task CreateUser_ShouldRejectDuplicateUsername()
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
        using var registerResponse = await client.PostAsJsonAsync("/api/users", registration);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        // Act
        using var tryRegisterResponse = await client.PostAsJsonAsync("/api/users", registration);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, tryRegisterResponse.StatusCode);
        var user = await registerResponse.Content.ReadFromJsonAsync<UserResponseDto>();
        Assert.NotNull(user);
        Assert.Equal(registration.Email, user.Email);
    }

    [Fact]
    public async Task Login_ShouldFail_WithWrongCredentials()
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
        LoginDto loginWrongEmail = new("wrong@email.com", "TestPassword123!");
        LoginDto loginWrongPassword = new("student1@email.com", "wrongPassword456!");
        using var registerResponse = await client.PostAsJsonAsync("/api/users", registration);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        // Wrong email
        using var wrongEmailResponse = await client.PostAsJsonAsync("/api/auth/login", loginWrongEmail);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongEmailResponse.StatusCode);
        using var checkLoginWrongEmail = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, checkLoginWrongEmail.StatusCode);

        // Wrong password
        using var wrongPasswordResponse = await client.PostAsJsonAsync("/api/auth/login", loginWrongPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPasswordResponse.StatusCode);
        using var checkLoginWrongPassword = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, checkLoginWrongPassword.StatusCode);
    }

    [Fact]
    public async Task Auth_PasswordShouldNotBeStoredInPlainText()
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
        UserRepository repository = new(Database.CreateConfiguration());

        CreateUserDto registration = new("student1@email.com", "TestPassword123!");
        LoginDto login = new(registration.Email, registration.Password);
        using var registerResponse = await client.PostAsJsonAsync("/api/users", registration);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        // Act
        using var response = await client.PostAsJsonAsync("/api/auth/login", login);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Check the response
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var user = body.GetProperty("user").Deserialize<UserResponseDto>(JsonSerializerOptions.Web);
        Assert.NotNull(user);
        Assert.Equal(registration.Email, user.Email);
        Assert.False(body.GetProperty("user").TryGetProperty("password", out _));
        Assert.False(body.GetProperty("user").TryGetProperty("passwordHash", out _));

        // Check the database
        User? dbUser = await repository.GetById(user.Id);
        Assert.NotNull(dbUser);
        Assert.NotEqual(registration.Password, dbUser.PasswordHash);
    }

    [Fact]
    public async Task AuthenticationIsRequiredToCreateAuctionsAndPlaceBids()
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
        CreateUserDto auctionUserRegistration = new("student1@email.com", "TestPassword123!");
        LoginDto auctionUserLogin = new(auctionUserRegistration.Email, auctionUserRegistration.Password);
        // Uppdaterad med de nya obligatoriska auktionsfälten.
        CreateAuctionDto createAuction = new(
            "Blu-ray player",
            "Full HD Blu-ray player in good condition",
            "Electronics",
            100m,
            DateTimeOffset.UtcNow.AddDays(-1),
            DateTimeOffset.UtcNow.AddDays(10));

        CreateUserDto bidUserRegistration = new("student2@email.com", "TestPassword456!");
        LoginDto bidUserLogin = new(bidUserRegistration.Email, bidUserRegistration.Password);
        CreateBidDto createBid = new(205.78m);

        using var registerResponse1 = await client.PostAsJsonAsync("/api/users", auctionUserRegistration);
        Assert.Equal(HttpStatusCode.Created, registerResponse1.StatusCode);
        var auctionUser = await registerResponse1.Content.ReadFromJsonAsync<UserResponseDto>();
        Assert.NotNull(auctionUser);

        using var registerResponse2 = await client.PostAsJsonAsync("/api/users", bidUserRegistration);
        Assert.Equal(HttpStatusCode.Created, registerResponse2.StatusCode);
        var bidUser = await registerResponse2.Content.ReadFromJsonAsync<UserResponseDto>();
        Assert.NotNull(bidUser);

        // Try to create an auction without login
        var failedCreateAuctionResponse = await client.PostAsJsonAsync("/api/auctions", createAuction);
        Assert.Equal(HttpStatusCode.Unauthorized, failedCreateAuctionResponse.StatusCode);

        // Login auction creator
        using var firstLoginResponse = await client.PostAsJsonAsync("/api/auth/login", auctionUserLogin);
        Assert.Equal(HttpStatusCode.OK, firstLoginResponse.StatusCode);

        // Create an auction with login
        var createAuctionResponse = await client.PostAsJsonAsync("/api/auctions", createAuction);
        Assert.Equal(HttpStatusCode.Created, createAuctionResponse.StatusCode);
        JsonElement auctionBody = await createAuctionResponse.Content.ReadFromJsonAsync<JsonElement>();
        // Läser auktionens uppgifter inklusive de nya fälten.
        Auction auction = new(
            auctionBody.GetProperty("id").Deserialize<int>(JsonSerializerOptions.Web),
            auctionBody.GetProperty("name").Deserialize<string>(JsonSerializerOptions.Web)!,
            auctionBody.GetProperty("description").Deserialize<string>(JsonSerializerOptions.Web)!,
            auctionBody.GetProperty("category").Deserialize<string>(JsonSerializerOptions.Web)!,
            auctionBody.GetProperty("startingPrice").Deserialize<decimal>(JsonSerializerOptions.Web),
            auctionBody.GetProperty("startTime").Deserialize<DateTimeOffset>(JsonSerializerOptions.Web),
            auctionBody.GetProperty("endTime").Deserialize<DateTimeOffset>(JsonSerializerOptions.Web),
            auctionBody.GetProperty("sellerId").Deserialize<int>(JsonSerializerOptions.Web)
        );
        Assert.Equal(createAuction.EndTime, auction.EndTime);
        Assert.Equal(createAuction.Name, auction.Name);
        Assert.Equal(auctionUser.Id, auction.SellerId);
        // Kontrollerar att de nya auktionsuppgifterna stämmer.
        Assert.Equal(createAuction.Description, auction.Description);
        Assert.Equal(createAuction.Category, auction.Category);
        Assert.Equal(createAuction.StartingPrice, auction.StartingPrice);
        Assert.Equal(createAuction.StartTime, auction.StartTime);

        // 6. Log out
        using var logoutResponse = await client.DeleteAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        // Add a bid without login
        var failedCreateBidResponse = await client.PostAsJsonAsync($"/api/auctions/{auction.Id}/bids", createBid);
        Assert.Equal(HttpStatusCode.Unauthorized, failedCreateBidResponse.StatusCode);

        // Login bidder
        using var secondLoginResponse = await client.PostAsJsonAsync("/api/auth/login", bidUserLogin);
        Assert.Equal(HttpStatusCode.OK, secondLoginResponse.StatusCode);

        // Add a bid with login
        var createBidResponse = await client.PostAsJsonAsync($"/api/auctions/{auction.Id}/bids", createBid);
        Assert.Equal(HttpStatusCode.Created, createBidResponse.StatusCode);
        JsonElement bidBody = await createBidResponse.Content.ReadFromJsonAsync<JsonElement>();
        Bid bid = new(
            bidBody.GetProperty("id").Deserialize<int>(JsonSerializerOptions.Web),
            bidBody.GetProperty("amount").Deserialize<decimal>(JsonSerializerOptions.Web),
            bidBody.GetProperty("time").Deserialize<DateTimeOffset>(JsonSerializerOptions.Web),
            bidBody.GetProperty("buyerId").Deserialize<int>(JsonSerializerOptions.Web),
            bidBody.GetProperty("auctionId").Deserialize<int>(JsonSerializerOptions.Web)
        );
        Assert.Equal(createBid.Amount, bid.Amount);
        Assert.Equal(bidUser.Id, bid.BuyerId);
        Assert.Equal(auction.Id, bid.AuctionId);
    }
}
