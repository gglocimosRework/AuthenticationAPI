namespace AuthenticationAPI.Models;

public record CreateProductModel(string Name, string Description, decimal Price, string Category);
public record ProductResponseModel(string Id, string Name, string Description, decimal Price, string Category, bool IsAvailable);