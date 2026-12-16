using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proyecto_Grupo1.Migrations
{
    /// <inheritdoc />
    public partial class CotizacionesPersistencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cotizaciones",
                columns: table => new
                {
                    IdCotizacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroCotizacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdEquipo = table.Column<int>(type: "int", nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Impuesto = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    VigenciaDias = table.Column<int>(type: "int", nullable: false),
                    FechaExpiracion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cotizaciones", x => x.IdCotizacion);
                    table.ForeignKey(
                        name: "FK_Cotizaciones_Clientes_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "Clientes",
                        principalColumn: "IdCliente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cotizaciones_Equipos_IdEquipo",
                        column: x => x.IdEquipo,
                        principalTable: "Equipos",
                        principalColumn: "IdEquipo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LogSistema",
                columns: table => new
                {
                    IdLog = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Usuario = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Modulo = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Accion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Detalle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IpOrigen = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogSistema", x => x.IdLog);
                });

            migrationBuilder.CreateTable(
                name: "CotizacionesDetalles",
                columns: table => new
                {
                    IdCotizacionDetalle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCotizacion = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CotizacionesDetalles", x => x.IdCotizacionDetalle);
                    table.ForeignKey(
                        name: "FK_CotizacionesDetalles_Cotizaciones_IdCotizacion",
                        column: x => x.IdCotizacion,
                        principalTable: "Cotizaciones",
                        principalColumn: "IdCotizacion",
                        onDelete: ReferentialAction.Restrict);
                });

            // Los permisos del módulo Cotizaciones (Modulo 7, RolModulos 11 y 12) ya
            // existen en esta base de datos (migración previa 20261210225327_CotizacionesPermisos,
            // cuyo archivo se perdió en el merge): se insertan solo si faltan, para que la
            // migración sea idempotente tanto aquí como en bases de datos nuevas.
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Modulos] WHERE [IdModulo] = 7)
BEGIN
    SET IDENTITY_INSERT [Modulos] ON;
    INSERT INTO [Modulos] ([IdModulo], [Nombre], [Controlador], [Accion], [Icono], [Orden], [Estado], [IdModuloAgrupado])
    VALUES (7, N'Cotizaciones', N'Cotizaciones', N'Index', NULL, 3, 1, 2);
    SET IDENTITY_INSERT [Modulos] OFF;
END;");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [RolesModulos] WHERE [IdRol] = 1 AND [IdModulo] = 7)
BEGIN
    SET IDENTITY_INSERT [RolesModulos] ON;
    INSERT INTO [RolesModulos] ([IdRolModulo], [IdRol], [IdModulo]) VALUES (11, 1, 7);
    SET IDENTITY_INSERT [RolesModulos] OFF;
END;

IF NOT EXISTS (SELECT 1 FROM [RolesModulos] WHERE [IdRol] = 3 AND [IdModulo] = 7)
BEGIN
    SET IDENTITY_INSERT [RolesModulos] ON;
    INSERT INTO [RolesModulos] ([IdRolModulo], [IdRol], [IdModulo]) VALUES (12, 3, 7);
    SET IDENTITY_INSERT [RolesModulos] OFF;
END;");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_IdCliente",
                table: "Cotizaciones",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_IdEquipo",
                table: "Cotizaciones",
                column: "IdEquipo");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_NumeroCotizacion",
                table: "Cotizaciones",
                column: "NumeroCotizacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CotizacionesDetalles_IdCotizacion",
                table: "CotizacionesDetalles",
                column: "IdCotizacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CotizacionesDetalles");

            migrationBuilder.DropTable(
                name: "LogSistema");

            migrationBuilder.DropTable(
                name: "Cotizaciones");

            migrationBuilder.DeleteData(
                table: "RolesModulos",
                keyColumn: "IdRolModulo",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RolesModulos",
                keyColumn: "IdRolModulo",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Modulos",
                keyColumn: "IdModulo",
                keyValue: 7);
        }
    }
}
