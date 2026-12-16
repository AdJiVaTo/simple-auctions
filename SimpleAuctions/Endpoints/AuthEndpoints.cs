using Microsoft.AspNetCore.Identity;
using SimpleAuctions.DTOs;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth/login");

        group.MapPost("", LoginAsync);
        group.MapGet("", CheckLoginAsync);
        group.MapDelete("", (Delegate)LogoutAsync);
    }

    public static async Task<IResult> LoginAsync(
        LoginDto data,
        HttpContext context,
        UserRepository repository,
        IPasswordHasher<User> hasher)
    {
        // Check parameters.
        if (string.IsNullOrWhiteSpace(data.Email) ||
            string.IsNullOrEmpty(data.Password) ||
            data.Email.Length > 254 ||
            data.Password.Length > 128)
        {
            return Results.BadRequest(new { message = "Email and password are required." });
        }

        // Get user from database.
        var user = await repository.GetByEmail(data.Email.Trim().ToLowerInvariant());

        // Return 401 if user wasn't found or password was invalid.
        if (user is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, data.Password)
            == PasswordVerificationResult.Failed)
        {
            return Results.Unauthorized();
        }

        // Begin session.
        await context.Session.LoadAsync();
        context.Session.SetInt32("UserId", user.Id);
        await context.Session.CommitAsync();

        // Return 200.
        return Results.Ok(new { user = new UserResponseDto(user.Id, user.Email) });
    }

    public static async Task<IResult> CheckLoginAsync(HttpContext context, UserRepository repository)
    {
        // Load session.
        await context.Session.LoadAsync();
        int? id = context.Session.GetInt32("UserId");

        // If there's no session, user is unauthorized.
        if (id is null)
            return Results.Unauthorized();

        // Check if the user is in the database.
        var user = await repository.GetById(id.Value);

        if (user is null)
        {
            context.Session.Clear();
            await context.Session.CommitAsync();
            return Results.Unauthorized();
        }

        return Results.Ok(new { authenticated = true, user = new UserResponseDto(user.Id, user.Email) });
    }

    public static async Task<IResult> LogoutAsync(HttpContext context)
    {
        await context.Session.LoadAsync();
        context.Session.Clear();
        await context.Session.CommitAsync();
        context.Response.Cookies.Delete("SimpleAuctions.Session");
        return Results.NoContent();
    }
}
