using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proyecto_Grupo1.Migrations
{
    /// <inheritdoc />
    public partial class CotizacionesPermisos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Modulos",
                columns: new[] { "IdModulo", "Accion", "Controlador", "Estado", "Icono", "IdModuloAgrupado", "Nombre", "Orden" },
                values: new object[] { 7, "Index", "Cotizaciones", true, null, 2, "Cotizaciones", 3 });

            migrationBuilder.InsertData(
                table: "RolesModulos",
                columns: new[] { "IdRolModulo", "IdModulo", "IdRol" },
                values: new object[,]
                {
                    { 11, 7, 1 },
                    { 12, 7, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
