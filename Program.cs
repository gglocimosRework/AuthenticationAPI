using Microsoft.EntityFrameworkCore;
using AuthenticationAPI.Data;
using AuthenticationAPI.Models;
using AuthenticationAPI.Endpoints;
using System.Security.Claims;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

// 1. Configura a autenticação com o Auth0
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.Authority = $"https://{builder.Configuration["Auth0:Domain"]}/";
    options.Audience = builder.Configuration["Auth0:Audience"];
});

// 2. Adiciona o serviço de autorização
builder.Services.AddAuthorization();

// 4. Configura o Banco de Dados SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Authentication first and then authorization respectively.
app.UseAuthentication(); // who are you?
app.UseAuthorization();  // what can you do?

app.MapUserEndpoints();
app.MapProductEndpoints();

app.Run();



