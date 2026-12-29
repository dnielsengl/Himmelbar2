using System.Text.Json.Schema;
using Himmelbar2.Api.Persistence;
using Microsoft.AspNetCore.Identity.Data;

namespace Himmelbar2.Api.EndPoints;

public static class UserEndPoints
{
    public static void MapUserEndPoints(
        this WebApplication app,
        List<User> users,
        JsonStorage storage,
        string userPath)
    {
        app.MapPost("/register", async (User user) =>
        {
            if (users.Any(u => u.Username == user.Username))
            return Results.Conflict("Username already exists");

            user.Id = users.Count == 0
            ? 1
            : users.Max(u => u.Id) + 1;

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

            user.PasswordHash = hasher.HashPassword(user, user.PasswordHash);

            users.Add(user);

            await storage.SaveAsync(userPath, users);

            return Results.Ok(new { user.Id, user.Username });
        });

        app.MapPost("/users/reset-password", async (ResetPasswordRequest request) =>
        {
            var user = users.FirstOrDefault(u => u.Username == request.Username);

            if (user == null)
                return Results.NotFound("User not found");
            
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

            user.PasswordHash = hasher.HashPassword(user, request.Password);

            await storage.SaveAsync(userPath, users);

            return Results.Ok("Password reset successful");
        });
    }    
}

public record ResetPasswordRequest(string Username, string Password);