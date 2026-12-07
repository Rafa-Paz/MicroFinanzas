using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microfinanzas.API.Middlewares;

using Microfinanzas.API.BaseDeDatos;

var builder = WebApplication.CreateBuilder(args);

// Registrar controladores
builder.Services.AddControllers();

// Configurar OpenAPI
builder.Services.AddOpenApi();

// Configurar SQLite
builder.Services.AddDbContext<MicrofinanzasDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configurar OpenAPI y Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();