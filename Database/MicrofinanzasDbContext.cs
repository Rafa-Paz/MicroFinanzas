using Microsoft.EntityFrameworkCore;
using Microfinanzas.API.Entidades;

namespace Microfinanzas.API.BaseDeDatos
{
    public class MicrofinanzasDbContext : DbContext
    {
        public MicrofinanzasDbContext(DbContextOptions<MicrofinanzasDbContext> options) : base(options)
        {
        }

        public DbSet<UsuarioEntity> Usuarios { get; set; }
        public DbSet<CategoriaEntity> Categorias { get; set; }
        public DbSet<TransaccionEntity> Transacciones { get; set; }
        public DbSet<PrestamoEntity> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UsuarioEntity>().HasIndex(x => x.DNI).IsUnique();
            modelBuilder.Entity<UsuarioEntity>().HasIndex(x => x.Correo).IsUnique();

            modelBuilder.Entity<TransaccionEntity>()
                .HasOne(x => x.Usuario)
                .WithMany(x => x.Transacciones)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TransaccionEntity>()
                .HasOne(x => x.Categoria)
                .WithMany(x => x.Transacciones)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PrestamoEntity>()
                .HasOne(x => x.Usuario)
                .WithMany(x => x.Prestamos)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Datos semilla iniciales para pruebas
            var fechaBase = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var usuarioId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var categoriaIngresoId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var categoriaEgresoId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var transaccion1Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var transaccion2Id = Guid.Parse("55555555-5555-5555-5555-555555555555");
            var prestamoId = Guid.Parse("66666666-6666-6666-6666-666666666666");

            modelBuilder.Entity<UsuarioEntity>().HasData(new UsuarioEntity
            {
                Id = usuarioId,
                FechaCreacion = fechaBase,
                Nombres = "Ana",
                Apellidos = "López",
                DNI = "0000000000001",
                Correo = "ana@example.com",
                MetaIngresoMensual = 12000m
            });

            modelBuilder.Entity<CategoriaEntity>().HasData(
                new CategoriaEntity
                {
                    Id = categoriaIngresoId,
                    FechaCreacion = fechaBase,
                    Nombre = "Ventas locales",
                    Tipo = "Ingreso",
                    Descripcion = "Ventas de microemprendimiento"
                },
                new CategoriaEntity
                {
                    Id = categoriaEgresoId,
                    FechaCreacion = fechaBase,
                    Nombre = "Materiales",
                    Tipo = "Egreso",
                    Descripcion = "Insumos de trabajo"
                }
            );

            modelBuilder.Entity<TransaccionEntity>().HasData(
                new TransaccionEntity
                {
                    Id = transaccion1Id,
                    FechaCreacion = fechaBase,
                    UsuarioId = usuarioId,
                    CategoriaId = categoriaIngresoId,
                    Monto = 8000m,
                    Descripcion = "Ventas del mes",
                    FechaTransaccion = fechaBase
                },
                new TransaccionEntity
                {
                    Id = transaccion2Id,
                    FechaCreacion = fechaBase,
                    UsuarioId = usuarioId,
                    CategoriaId = categoriaEgresoId,
                    Monto = 3000m,
                    Descripcion = "Compra de insumos",
                    FechaTransaccion = fechaBase
                }
            );

            modelBuilder.Entity<PrestamoEntity>().HasData(new PrestamoEntity
            {
                Id = prestamoId,
                FechaCreacion = fechaBase,
                UsuarioId = usuarioId,
                MontoPrincipal = 6000m,
                TasaInteresAnual = 12m,
                PlazoMeses = 12,
                TipoInteres = "Compuesto",
                Estado = "Activo",
                FechaInicio = fechaBase
            });
        }
    }
}
