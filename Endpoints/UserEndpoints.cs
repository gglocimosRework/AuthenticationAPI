using AuthenticationAPI.Data;
using AuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AuthenticationAPI.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        // 1. Rota Pública: Registrar um usuário real no banco
        app.MapPost("/api/users/register", async (RegisterModel model, AppDbContext db) =>
        {
            var userExists = await db.Users.AnyAsync(u => u.Email == model.Email);
            if (userExists)
            {
                return Results.BadRequest(new { message = "Este e-mail já está cadastrado." });
            }

            var newUser = new User
            {
                Username = model.Username,
                Email = model.Email,
                Bio = "Olá! Eu sou um novo usuário."
            };

            db.Users.Add(newUser);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = $"Usuário {newUser.Username} registrado com sucesso no banco de dados!" });
})
        .WithName("RegisterUser");

        // 2. Criação ÚNICA do grupo protegido
        var userProtectedGroup = app.MapGroup("/api/users")
                                    .RequireAuthorization();

        // 3. Rota Privada: Buscar o perfil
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

        // 4. Rota Privada: Atualizar a biografia
        userProtectedGroup.MapPut("/profile", async (UpdateProfileModel model, AppDbContext db) =>
        {
            var user = await db.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return Results.NotFound(new { message = "Usuário não encontrado para atualizar." });
            }

            user.Bio = model.Bio;
            await db.SaveChangesAsync();

            return Results.Ok(new { 
                message = "Profile updated successfully no banco de dados!", 
                updatedBio = user.Bio 
            });
        })
        .WithName("UpdateProfile");
    }
}