using AuthenticationAPI.Data;
using AuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAPI.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        // 1. Rota Pública: Qualquer cliente pode listar o cardápio completo
        app.MapGet("/api/products", async (AppDbContext db) =>
        {
            var products = await db.Products
                                   .Where(p => p.IsAvailable) // Só traz o que está disponível
                                   .Select(p => new ProductResponseModel(
                                       p.Id, p.Name, p.Description, p.Price, p.Category, p.IsAvailable
                                   ))
                                   .ToListAsync();

            return Results.Ok(products);
        })
        .WithName("GetMenu");

        // 2. Rota Protegida: Apenas administradores/usuários logados podem cadastrar produtos
        app.MapPost("/api/products", async (CreateProductModel model, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0)
            {
                return Results.BadRequest(new { message = "Nome do produto e preço válido são obrigatórios." });
            }

            var newProduct = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Category = model.Category
            };

            db.Products.Add(newProduct);
            await db.SaveChangesAsync();

            return Results.Created($"/api/products/{newProduct.Id}", new { 
                message = "Produto adicionado ao cardápio com sucesso!", 
                productId = newProduct.Id 
            });
        })
        .RequireAuthorization() // 🔒 Trancado com Auth0!
        .WithName("CreateProduct");
        
        // 3. Rota Protegida: Atualizar os dados de um produto existente pelo ID
        app.MapPut("/api/products/{id}", async (string id, CreateProductModel model, AppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return Results.NotFound(new { message = "Produto não encontrado para atualização." });
            }

            if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0)
            {
                return Results.BadRequest(new { message = "Nome inválido e preço maior que zero são obrigatórios." });
            }

            // Atualiza os campos do produto com os dados novos
            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.Category = model.Category;

            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Produto atualizado com sucesso no cardápio!", productId = product.Id });
        })
        .RequireAuthorization()
        .WithName("UpdateProduct");

        // 4. Rota Protegida: Deletar um produto do cardápio pelo ID
        app.MapDelete("/api/products/{id}", async (string id, AppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return Results.NotFound(new { message = "Produto não encontrado para remoção." });
            }

            // Remove o produto do contexto e salva
            db.Products.Remove(product);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = $"Produto '{product.Name}' removido com sucesso do cardápio." });
        })
        .RequireAuthorization()
        .WithName("DeleteProduct");
    }
    
}
