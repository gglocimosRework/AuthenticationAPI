using Microsoft.EntityFrameworkCore;
using AuthenticationAPI.Models;

namespace AuthenticationAPI.Data;



public class AppDbContext : DbContext
{
    // Construtor usado pela API em tempo de execução
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Construtor padrão para as ferramentas do 'dotnet ef'
    public AppDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
    }

    // A nossa tabela
    public DbSet<User> Users => Set<User>();
// 🎯 ADICIONE ESTA LINHA: A nova tabela de produtos
    public DbSet<Product> Products => Set<Product>();
}