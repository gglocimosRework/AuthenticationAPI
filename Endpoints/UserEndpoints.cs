using AuthenticationAPI.Data;
using AuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AuthenticationAPI.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        // 1. Public route: User Registration (POST /api/users/register)
        app.MapPost("/api/users/register", async (RegisterModel model, AppDbContext db) =>
        {
            var userExists = await db.Users.AnyAsync(u => u.Email == model.Email);
            if (userExists)
            {
                return Results.BadRequest(new { message = "This email is already registered." });
            }

            var newUser = new User
            {
                Username = model.Username,
                Email = model.Email,
                Bio = "Hello! I am a new user."
            };

            db.Users.Add(newUser);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = $"User {newUser.Username} registered successfully in the database!" });
})
        .WithName("RegisterUser");

        // 2. Public route: User Login (POST /api/users/login)
        var userProtectedGroup = app.MapGroup("/api/users")
                                    .RequireAuthorization();

        // 3. Private route: Get user profile (GET /api/users/profile)
        userProtectedGroup.MapGet("/profile", async (ClaimsPrincipal userPrincipal, AppDbContext db) =>
        {
            var userEmail = userPrincipal.FindFirst(ClaimTypes.Email)?.Value 
                            ?? userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await db.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return Results.NotFound(new { message = "No User Found. Please Register First." });
            }

            return Results.Ok(new UserProfileModel(
                Id: user.Id,
                FullName: user.Username, 
                Email: user.Email,
                Bio: user.Bio,
                CreatedAt: user.CreatedAt
            ));
        })
        .WithName("GetUserProfile");

        // 4. Private route: Update user profile (PUT /api/users/profile)
        userProtectedGroup.MapPut("/profile", async (UpdateProfileModel model, AppDbContext db) =>
        {
            var user = await db.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return Results.NotFound(new { message = "User not found for update." });
            }

            user.Bio = model.Bio;
            await db.SaveChangesAsync();

            return Results.Ok(new { 
                message = "Profile updated successfully!", 
                updatedBio = user.Bio 
            });
        })
        .WithName("UpdateProfile");
    }
}