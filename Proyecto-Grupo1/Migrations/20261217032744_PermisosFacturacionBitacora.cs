using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proyecto_Grupo1.Migrations
{
    /// <inheritdoc />
    public partial class PermisosFacturacionBitacora : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Los permisos pueden existir ya en bases de datos donde corrió un
            // Seed_Demo.sql manual: se insertan solo si faltan (idempotente),
            // igual que en la migración CotizacionesPersistencia.
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Modulos] WHERE [IdModulo] = 8)
BEGIN
    SET IDENTITY_INSERT [Modulos] ON;
    INSERT INTO [Modulos] ([IdModulo], [Accion], [Controlador], [Estado], [Icono], [IdModuloAgrupado], [Nombre], [Orden])
    VALUES (8, N'Index', N'Facturacion', 1, NULL, 2, N'Facturación y Pagos', 4);
    SET IDENTITY_INSERT [Modulos] OFF;
END;

IF NOT EXISTS (SELECT 1 FROM [Modulos] WHERE [IdModulo] = 9)
BEGIN
    SET IDENTITY_INSERT [Modulos] ON;
    INSERT INTO [Modulos] ([IdModulo], [Accion], [Controlador], [Estado], [Icono], [IdModuloAgrupado], [Nombre], [Orden])
    VALUES (9, N'Index', N'Logs', 1, NULL, 1, N'Bitácora del sistema', 3);
    SET IDENTITY_INSERT [Modulos] OFF;
END;");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [RolesModulos] WHERE [IdRolModulo] = 13)
BEGIN
    SET IDENTITY_INSERT [RolesModulos] ON;
    INSERT INTO [RolesModulos] ([IdRolModulo], [IdRol], [IdModulo]) VALUES (13, 1, 8);
    SET IDENTITY_INSERT [RolesModulos] OFF;
END;

IF NOT EXISTS (SELECT 1 FROM [RolesModulos] WHERE [IdRolModulo] = 14)
BEGIN
    SET IDENTITY_INSERT [RolesModulos] ON;
    INSERT INTO [RolesModulos] ([IdRolModulo], [IdRol], [IdModulo]) VALUES (14, 2, 8);
    SET IDENTITY_INSERT [RolesModulos] OFF;
END;

IF NOT EXISTS (SELECT 1 FROM [RolesModulos] WHERE [IdRolModulo] = 15)
BEGIN
    SET IDENTITY_INSERT [RolesModulos] ON;
    INSERT INTO [RolesModulos] ([IdRolModulo], [IdRol], [IdModulo]) VALUES (15, 1, 9);
    SET IDENTITY_INSERT [RolesModulos] OFF;
END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Borrado con guards para que el revert no falle si las filas no existen.
            migrationBuilder.Sql("DELETE FROM [RolesModulos] WHERE [IdRolModulo] IN (13, 14, 15);");
            migrationBuilder.Sql("DELETE FROM [Modulos] WHERE [IdModulo] IN (8, 9);");
        }
    }
}
