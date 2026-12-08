using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microfinanzas.API.Middlewares;
using Microfinanzas.API.BaseDeDatos;
using Microfinanzas.API.Servicios.Usuarios;
using Microfinanzas.API.Servicios.Categorias;
using Microfinanzas.API.Servicios.Transacciones;
using Microfinanzas.API.Servicios.Calculadora;
using Microfinanzas.API.Servicios.Prestamos;

var builder = WebApplication.CreateBuilder(args);

// Registrar controladores
builder.Services.AddControllers();

// Configurar OpenAPI
builder.Services.AddOpenApi();

// Configurar SQLite
builder.Services.AddDbContext<MicrofinanzasDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias de los 5 servicios
builder.Services.AddTransient<IUsuarioService, UsuarioService>();
builder.Services.AddTransient<ICategoriaService, CategoriaService>();
builder.Services.AddTransient<ITransaccionService, TransaccionService>();
builder.Services.AddTransient<ICalculadoraFinancieraService, CalculadoraFinancieraService>();
builder.Services.AddTransient<IPrestamoService, PrestamoService>();

var app = builder.Build();

// Middleware global de manejo de excepciones
app.UseMiddleware<ManejoExcepcionesMiddleware>();

// Configurar OpenAPI y Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();