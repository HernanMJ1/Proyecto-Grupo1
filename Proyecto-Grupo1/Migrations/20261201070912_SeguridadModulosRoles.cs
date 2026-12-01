using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proyecto_Grupo1.Migrations
{
    /// <inheritdoc />
    public partial class SeguridadModulosRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Roles",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Roles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "Roles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ModulosAgrupados",
                columns: table => new
                {
                    IdModuloAgrupado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Icono = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModulosAgrupados", x => x.IdModuloAgrupado);
                });

            migrationBuilder.CreateTable(
                name: "Modulos",
                columns: table => new
                {
                    IdModulo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Controlador = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Accion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Icono = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    IdModuloAgrupado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modulos", x => x.IdModulo);
                    table.ForeignKey(
                        name: "FK_Modulos_ModulosAgrupados_IdModuloAgrupado",
                        column: x => x.IdModuloAgrupado,
                        principalTable: "ModulosAgrupados",
                        principalColumn: "IdModuloAgrupado",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolesModulos",
                columns: table => new
                {
                    IdRolModulo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    IdModulo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolesModulos", x => x.IdRolModulo);
                    table.ForeignKey(
                        name: "FK_RolesModulos_Modulos_IdModulo",
                        column: x => x.IdModulo,
                        principalTable: "Modulos",
                        principalColumn: "IdModulo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolesModulos_Roles_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Roles",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Empleados",
                columns: new[] { "IdEmpleado", "Apellido", "ContrasenaHash", "Correo", "Especialidad", "Estado", "IdRol", "Nombre", "Usuario" },
                values: new object[] { 1, "Sistema", "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "admin@smstaller.com", "Administración General", true, 1, "Administrador", "admin" });

            migrationBuilder.InsertData(
                table: "ModulosAgrupados",
                columns: new[] { "IdModuloAgrupado", "Estado", "Icono", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, true, null, "Seguridad", 1 },
                    { 2, true, null, "Taller", 2 },
                    { 3, true, null, "Inventario", 3 }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 1,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 2,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 3,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 4,
                column: "Estado",
                value: true);

            migrationBuilder.InsertData(
                table: "Modulos",
                columns: new[] { "IdModulo", "Accion", "Controlador", "Estado", "Icono", "IdModuloAgrupado", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, "Index", "Roles", true, null, 1, "Roles y Permisos", 1 },
                    { 2, "Index", "Empleados", true, null, 1, "Empleados", 2 },
                    { 3, "Index", "Clientes", true, null, 2, "Clientes", 1 },
                    { 4, "Index", "Ordenes", true, null, 2, "Órdenes de Servicio", 2 },
                    { 5, "Index", "Repuestos", true, null, 3, "Repuestos", 1 },
                    { 6, "Index", "Proveedores", true, null, 3, "Proveedores", 2 }
                });

            migrationBuilder.InsertData(
                table: "RolesModulos",
                columns: new[] { "IdRolModulo", "IdModulo", "IdRol" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 1 },
                    { 4, 4, 1 },
                    { 5, 5, 1 },
                    { 6, 6, 1 },
                    { 7, 3, 2 },
                    { 8, 4, 2 },
                    { 9, 4, 3 },
                    { 10, 5, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Modulos_IdModuloAgrupado",
                table: "Modulos",
                column: "IdModuloAgrupado");

            migrationBuilder.CreateIndex(
                name: "IX_RolesModulos_IdModulo",
                table: "RolesModulos",
                column: "IdModulo");

            migrationBuilder.CreateIndex(
                name: "IX_RolesModulos_IdRol_IdModulo",
                table: "RolesModulos",
                columns: new[] { "IdRol", "IdModulo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolesModulos");

            migrationBuilder.DropTable(
                name: "Modulos");

            migrationBuilder.DropTable(
                name: "ModulosAgrupados");

            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "IdEmpleado",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Roles");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Roles",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Roles",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);
        }
    }
}
