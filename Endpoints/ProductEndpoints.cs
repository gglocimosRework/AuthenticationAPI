using AuthenticationAPI.Data;
using AuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAPI.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        // Public route: Get all available products (GET /api/products)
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

        // Private route: Only administrators/logged-in users can register products
        app.MapPost("/api/products", async (CreateProductModel model, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0)
            {
                return Results.BadRequest(new { message = "Product name and valid price are required." });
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
                message = "Product added to the menu successfully!", 
                productId = newProduct.Id 
            });
        })
        .RequireAuthorization() // Locked
        .WithName("CreateProduct");
        
        // Private route: Update the details of an existing product by ID
        app.MapPut("/api/products/{id}", async (string id, CreateProductModel model, AppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return Results.NotFound(new { message = "Product not found for update." });
            }

            if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0)
            {
                return Results.BadRequest(new { message = "Invalid product name and valid price are required." });
            }

            // Update the product details with new data from the request model
            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.Category = model.Category;

            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Product updated successfully!", productId = product.Id });
        })
        .RequireAuthorization()
        .WithName("UpdateProduct");

        // Private route: Delete a product from the menu by ID
        app.MapDelete("/api/products/{id}", async (string id, AppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return Results.NotFound(new { message = "Product not found for deletion." });
            }

            // Remove the product from the database, also saving the changes to persist the deletion
            db.Products.Remove(product);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = $"Product '{product.Name}' deleted successfully from the menu." });
        })
        .RequireAuthorization()
        .WithName("DeleteProduct");
    }
    
}
