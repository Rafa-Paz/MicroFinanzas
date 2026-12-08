using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace proyecto_POO.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    creado_por_id = table.Column<Guid>(type: "TEXT", nullable: true),
                    fecha_actualizacion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    actualizado_por_id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    nombres = table.Column<string>(type: "TEXT", nullable: false),
                    apellidos = table.Column<string>(type: "TEXT", nullable: false),
                    dni = table.Column<string>(type: "TEXT", nullable: false),
                    correo = table.Column<string>(type: "TEXT", nullable: false),
                    meta_ingreso_mensual = table.Column<decimal>(type: "TEXT", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    creado_por_id = table.Column<Guid>(type: "TEXT", nullable: true),
                    fecha_actualizacion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    actualizado_por_id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "prestamos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    usuario_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    monto_principal = table.Column<decimal>(type: "TEXT", nullable: false),
                    tasa_interes_anual = table.Column<decimal>(type: "TEXT", nullable: false),
                    plazo_meses = table.Column<int>(type: "INTEGER", nullable: false),
                    tipo_interes = table.Column<string>(type: "TEXT", nullable: false),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    creado_por_id = table.Column<Guid>(type: "TEXT", nullable: true),
                    fecha_actualizacion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    actualizado_por_id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prestamos", x => x.id);
                    table.ForeignKey(
                        name: "FK_prestamos_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transacciones",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    usuario_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    categoria_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    monto = table.Column<decimal>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: false),
                    fecha_transaccion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    creado_por_id = table.Column<Guid>(type: "TEXT", nullable: true),
                    fecha_actualizacion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    actualizado_por_id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transacciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_transacciones_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_transacciones_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "categorias",
                columns: new[] { "id", "actualizado_por_id", "creado_por_id", "descripcion", "fecha_actualizacion", "fecha_creacion", "nombre", "tipo" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222222"), null, null, "Ventas de microemprendimiento", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ventas locales", "Ingreso" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), null, null, "Insumos de trabajo", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Materiales", "Egreso" }
                });

            migrationBuilder.InsertData(
                table: "usuarios",
                columns: new[] { "id", "actualizado_por_id", "apellidos", "correo", "creado_por_id", "dni", "fecha_actualizacion", "fecha_creacion", "meta_ingreso_mensual", "nombres" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), null, "López", "ana@example.com", null, "0000000000001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 12000m, "Ana" });

            migrationBuilder.InsertData(
                table: "prestamos",
                columns: new[] { "id", "actualizado_por_id", "creado_por_id", "estado", "fecha_actualizacion", "fecha_creacion", "fecha_inicio", "monto_principal", "plazo_meses", "tasa_interes_anual", "tipo_interes", "usuario_id" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), null, null, "Activo", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6000m, 12, 12m, "Compuesto", new Guid("11111111-1111-1111-1111-111111111111") });

            migrationBuilder.InsertData(
                table: "transacciones",
                columns: new[] { "id", "actualizado_por_id", "categoria_id", "creado_por_id", "descripcion", "fecha_actualizacion", "fecha_creacion", "fecha_transaccion", "monto", "usuario_id" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444444"), null, new Guid("22222222-2222-2222-2222-222222222222"), null, "Ventas del mes", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 8000m, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("55555555-5555-5555-5555-555555555555"), null, new Guid("33333333-3333-3333-3333-333333333333"), null, "Compra de insumos", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3000m, new Guid("11111111-1111-1111-1111-111111111111") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_prestamos_usuario_id",
                table: "prestamos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_transacciones_categoria_id",
                table: "transacciones",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_transacciones_usuario_id",
                table: "transacciones",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_correo",
                table: "usuarios",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_dni",
                table: "usuarios",
                column: "dni",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "prestamos");

            migrationBuilder.DropTable(
                name: "transacciones");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
