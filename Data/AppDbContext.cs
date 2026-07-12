using Microsoft.EntityFrameworkCore;
using AuthenticationAPI.Models;

namespace AuthenticationAPI.Data;



public class AppDbContext : DbContext
{
    // Used for dependency injection in the Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Default constructor for the 'dotnet ef' tools
    public AppDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
    }

    // DbSet for the User entity
    public DbSet<User> Users => Set<User>();
// DbSet for the Product entity
    public DbSet<Product> Products => Set<Product>();
}