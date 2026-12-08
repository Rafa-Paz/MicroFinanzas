using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microfinanzas.API.Middlewares;
using Microfinanzas.API.Servicios.Usuarios;
using Microfinanzas.API.Servicios.Categorias;

using Microfinanzas.API.BaseDeDatos;
using Microfinanzas.API.Servicios.Calculadora;
using Microfinanzas.API.Servicios.Prestamos;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<IUsuarioService, UsuarioService>();
builder.Services.AddTransient<ICategoriaService, CategoriaService>();

// Registrar controladores
builder.Services.AddControllers();

// Configurar OpenAPI
builder.Services.AddOpenApi();

// Configurar SQLite
builder.Services.AddDbContext<MicrofinanzasDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));
        
builder.Services.AddTransient<ICalculadoraFinancieraService, CalculadoraFinancieraService>();
builder.Services.AddTransient<IPrestamoService, PrestamoService>();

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