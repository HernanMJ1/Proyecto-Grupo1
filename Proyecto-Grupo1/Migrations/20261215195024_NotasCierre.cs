using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Grupo1.Migrations
{
    /// <inheritdoc />
    public partial class NotasCierre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NotasCierre",
                table: "OrdenesServicio",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ServiciosCatalogo",
                columns: table => new
                {
                    ServicioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    PrecioBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TiempoEstimadoHoras = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiciosCatalogo", x => x.ServicioId);
                });

            migrationBuilder.CreateTable(
                name: "ServiciosRealizados",
                columns: table => new
                {
                    ServicioRealizadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenId = table.Column<int>(type: "int", nullable: false),
                    ServicioId = table.Column<int>(type: "int", nullable: true),
                    NombreServicio = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DetalleEjecucion = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    TecnicoResponsable = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    HorasEmpleadas = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaRealizacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiciosRealizados", x => x.ServicioRealizadoId);
                    table.ForeignKey(
                        name: "FK_ServiciosRealizados_ServiciosCatalogo_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "ServiciosCatalogo",
                        principalColumn: "ServicioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosRealizados_ServicioId",
                table: "ServiciosRealizados",
                column: "ServicioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiciosRealizados");

            migrationBuilder.DropTable(
                name: "ServiciosCatalogo");

            migrationBuilder.DropColumn(
                name: "NotasCierre",
                table: "OrdenesServicio");
        }
    }
}
