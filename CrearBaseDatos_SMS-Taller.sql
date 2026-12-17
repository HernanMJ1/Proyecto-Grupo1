-- ===========================================================================
-- SMS-Taller - Script de creación de base de datos (SQL Server)
-- Generado con: dotnet ef migrations script --idempotent
-- Uso en MonsterASP.NET:
--   1. Creá la base de datos vacía desde el panel de MonsterASP.
--   2. Copiá el nombre/usuario/contraseña y actualizá el "ConnectionStrings"
--      de appsettings.json (MonsterASP no usa autenticación de Windows:
--      Server=tuhost;Database=tuBD;User Id=usuario;Password=clave;TrustServerCertificate=True).
--   3. Ejecutá este script completo contra esa base de datos desde el
--      administrador SQL de MonsterASP (admite bloques GO).
--   El script es idempotente: se puede ejecutar más de una vez sin error.
--   Incluye: esquema completo + datos semilla (roles, empleado admin,
--   módulos, permisos por rol y el módulo Cotizaciones).
--   NOTA: aún no incluye el módulo Facturación (pendiente de definir grupo
--   y roles destino).
-- ===========================================================================

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Clientes] (
        [IdCliente] int NOT NULL IDENTITY,
        [Nombre] nvarchar(150) NOT NULL,
        [Identidad] nvarchar(30) NOT NULL,
        [Telefono] nvarchar(30) NOT NULL,
        [Correo] nvarchar(160) NULL,
        [Direccion] nvarchar(250) NULL,
        [Estado] bit NOT NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([IdCliente])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Proveedores] (
        [IdProveedor] int NOT NULL IDENTITY,
        [Nombre] nvarchar(120) NOT NULL,
        [Telefono] nvarchar(30) NOT NULL,
        [Correo] nvarchar(160) NULL,
        [Direccion] nvarchar(200) NULL,
        CONSTRAINT [PK_Proveedores] PRIMARY KEY ([IdProveedor])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Roles] (
        [IdRol] int NOT NULL IDENTITY,
        [Nombre] nvarchar(80) NOT NULL,
        [Descripcion] nvarchar(255) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([IdRol])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Servicios] (
        [IdServicio] int NOT NULL IDENTITY,
        [Nombre] nvarchar(120) NOT NULL,
        [Descripcion] nvarchar(255) NULL,
        [PrecioBase] decimal(12,2) NOT NULL,
        CONSTRAINT [PK_Servicios] PRIMARY KEY ([IdServicio])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Equipos] (
        [IdEquipo] int NOT NULL IDENTITY,
        [Tipo] nvarchar(80) NOT NULL,
        [Marca] nvarchar(80) NOT NULL,
        [Modelo] nvarchar(80) NOT NULL,
        [NumSerie] nvarchar(120) NOT NULL,
        [Descripcion] nvarchar(300) NULL,
        [IdCliente] int NOT NULL,
        CONSTRAINT [PK_Equipos] PRIMARY KEY ([IdEquipo]),
        CONSTRAINT [FK_Equipos_Clientes_IdCliente] FOREIGN KEY ([IdCliente]) REFERENCES [Clientes] ([IdCliente]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Repuestos] (
        [IdRepuesto] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Descripcion] nvarchar(255) NULL,
        [Stock] int NOT NULL,
        [StockMinimo] int NOT NULL,
        [PrecioCompra] decimal(12,2) NOT NULL,
        [PrecioVenta] decimal(12,2) NOT NULL,
        [IdProveedor] int NOT NULL,
        CONSTRAINT [PK_Repuestos] PRIMARY KEY ([IdRepuesto]),
        CONSTRAINT [FK_Repuestos_Proveedores_IdProveedor] FOREIGN KEY ([IdProveedor]) REFERENCES [Proveedores] ([IdProveedor]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Empleados] (
        [IdEmpleado] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Apellido] nvarchar(100) NOT NULL,
        [Correo] nvarchar(160) NOT NULL,
        [Usuario] nvarchar(50) NOT NULL,
        [ContrasenaHash] nvarchar(255) NOT NULL,
        [Especialidad] nvarchar(100) NULL,
        [Estado] bit NOT NULL,
        [IdRol] int NOT NULL,
        CONSTRAINT [PK_Empleados] PRIMARY KEY ([IdEmpleado]),
        CONSTRAINT [FK_Empleados_Roles_IdRol] FOREIGN KEY ([IdRol]) REFERENCES [Roles] ([IdRol]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [OrdenesServicio] (
        [IdOrden] int NOT NULL IDENTITY,
        [NumeroOrden] nvarchar(20) NOT NULL,
        [FechaIngreso] datetime2 NOT NULL,
        [FechaEntregaEstimada] datetime2 NULL,
        [FechaEntregaReal] datetime2 NULL,
        [ProblemaReportado] nvarchar(500) NOT NULL,
        [Estado] nvarchar(35) NOT NULL,
        [AccesoriosRecibidos] nvarchar(300) NULL,
        [IdCliente] int NOT NULL,
        [IdEquipo] int NOT NULL,
        [IdTecnico] int NULL,
        CONSTRAINT [PK_OrdenesServicio] PRIMARY KEY ([IdOrden]),
        CONSTRAINT [FK_OrdenesServicio_Clientes_IdCliente] FOREIGN KEY ([IdCliente]) REFERENCES [Clientes] ([IdCliente]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrdenesServicio_Empleados_IdTecnico] FOREIGN KEY ([IdTecnico]) REFERENCES [Empleados] ([IdEmpleado]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrdenesServicio_Equipos_IdEquipo] FOREIGN KEY ([IdEquipo]) REFERENCES [Equipos] ([IdEquipo]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [DetallesRepuesto] (
        [IdDetalleRep] int NOT NULL IDENTITY,
        [Cantidad] int NOT NULL,
        [Precio] decimal(12,2) NOT NULL,
        [IdOrden] int NOT NULL,
        [IdRepuesto] int NOT NULL,
        CONSTRAINT [PK_DetallesRepuesto] PRIMARY KEY ([IdDetalleRep]),
        CONSTRAINT [FK_DetallesRepuesto_OrdenesServicio_IdOrden] FOREIGN KEY ([IdOrden]) REFERENCES [OrdenesServicio] ([IdOrden]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DetallesRepuesto_Repuestos_IdRepuesto] FOREIGN KEY ([IdRepuesto]) REFERENCES [Repuestos] ([IdRepuesto]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [DetallesServicio] (
        [IdDetalleServ] int NOT NULL IDENTITY,
        [Cantidad] int NOT NULL,
        [Precio] decimal(12,2) NOT NULL,
        [IdOrden] int NOT NULL,
        [IdServicio] int NOT NULL,
        CONSTRAINT [PK_DetallesServicio] PRIMARY KEY ([IdDetalleServ]),
        CONSTRAINT [FK_DetallesServicio_OrdenesServicio_IdOrden] FOREIGN KEY ([IdOrden]) REFERENCES [OrdenesServicio] ([IdOrden]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DetallesServicio_Servicios_IdServicio] FOREIGN KEY ([IdServicio]) REFERENCES [Servicios] ([IdServicio]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Diagnosticos] (
        [IdDiagnostico] int NOT NULL IDENTITY,
        [Fecha] datetime2 NOT NULL,
        [Descripcion] nvarchar(600) NOT NULL,
        [CostoEstimado] decimal(12,2) NOT NULL,
        [TiempoEstimadoDias] int NULL,
        [Aprobado] bit NULL,
        [ObservacionesCliente] nvarchar(300) NULL,
        [IdOrden] int NOT NULL,
        [IdTecnico] int NOT NULL,
        CONSTRAINT [PK_Diagnosticos] PRIMARY KEY ([IdDiagnostico]),
        CONSTRAINT [FK_Diagnosticos_Empleados_IdTecnico] FOREIGN KEY ([IdTecnico]) REFERENCES [Empleados] ([IdEmpleado]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Diagnosticos_OrdenesServicio_IdOrden] FOREIGN KEY ([IdOrden]) REFERENCES [OrdenesServicio] ([IdOrden]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Facturas] (
        [IdFactura] int NOT NULL IDENTITY,
        [Fecha] datetime2 NOT NULL,
        [Subtotal] decimal(12,2) NOT NULL,
        [Impuesto] decimal(12,2) NOT NULL,
        [Total] decimal(12,2) NOT NULL,
        [Estado] nvarchar(25) NOT NULL,
        [IdOrden] int NOT NULL,
        CONSTRAINT [PK_Facturas] PRIMARY KEY ([IdFactura]),
        CONSTRAINT [FK_Facturas_OrdenesServicio_IdOrden] FOREIGN KEY ([IdOrden]) REFERENCES [OrdenesServicio] ([IdOrden]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [MovimientosInventario] (
        [IdMovimiento] int NOT NULL IDENTITY,
        [Tipo] nvarchar(20) NOT NULL,
        [Cantidad] int NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [Motivo] nvarchar(250) NULL,
        [IdRepuesto] int NOT NULL,
        [IdEmpleado] int NOT NULL,
        [IdOrden] int NULL,
        CONSTRAINT [PK_MovimientosInventario] PRIMARY KEY ([IdMovimiento]),
        CONSTRAINT [FK_MovimientosInventario_Empleados_IdEmpleado] FOREIGN KEY ([IdEmpleado]) REFERENCES [Empleados] ([IdEmpleado]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MovimientosInventario_OrdenesServicio_IdOrden] FOREIGN KEY ([IdOrden]) REFERENCES [OrdenesServicio] ([IdOrden]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MovimientosInventario_Repuestos_IdRepuesto] FOREIGN KEY ([IdRepuesto]) REFERENCES [Repuestos] ([IdRepuesto]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE TABLE [Pagos] (
        [IdPago] int NOT NULL IDENTITY,
        [Fecha] datetime2 NOT NULL,
        [Monto] decimal(12,2) NOT NULL,
        [Metodo] nvarchar(30) NOT NULL,
        [Referencia] nvarchar(100) NULL,
        [IdFactura] int NOT NULL,
        CONSTRAINT [PK_Pagos] PRIMARY KEY ([IdPago]),
        CONSTRAINT [FK_Pagos_Facturas_IdFactura] FOREIGN KEY ([IdFactura]) REFERENCES [Facturas] ([IdFactura]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdRol', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([IdRol], [Descripcion], [Nombre])
    VALUES (1, N''Gestiona usuarios, roles, inventario, proveedores y reportes'', N''Administrador''),
    (2, N''Registra clientes y equipos, crea órdenes, factura y entrega equipos'', N''Recepcionista''),
    (3, N''Registra diagnósticos, cotizaciones, estado de reparación y repuestos usados'', N''Técnico''),
    (4, N''Consulta el estado de su orden en línea y aprueba o rechaza cotizaciones'', N''Cliente'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdRol', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_Identidad] ON [Clientes] ([Identidad]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_DetallesRepuesto_IdOrden] ON [DetallesRepuesto] ([IdOrden]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_DetallesRepuesto_IdRepuesto] ON [DetallesRepuesto] ([IdRepuesto]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_DetallesServicio_IdOrden] ON [DetallesServicio] ([IdOrden]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_DetallesServicio_IdServicio] ON [DetallesServicio] ([IdServicio]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_Diagnosticos_IdOrden] ON [Diagnosticos] ([IdOrden]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_Diagnosticos_IdTecnico] ON [Diagnosticos] ([IdTecnico]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Empleados_Correo] ON [Empleados] ([Correo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_Empleados_IdRol] ON [Empleados] ([IdRol]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Empleados_Usuario] ON [Empleados] ([Usuario]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_Equipos_IdCliente] ON [Equipos] ([IdCliente]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Equipos_NumSerie] ON [Equipos] ([NumSerie]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Facturas_IdOrden] ON [Facturas] ([IdOrden]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_MovimientosInventario_IdEmpleado] ON [MovimientosInventario] ([IdEmpleado]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_MovimientosInventario_IdOrden] ON [MovimientosInventario] ([IdOrden]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_MovimientosInventario_IdRepuesto] ON [MovimientosInventario] ([IdRepuesto]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_OrdenesServicio_IdCliente] ON [OrdenesServicio] ([IdCliente]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_OrdenesServicio_IdEquipo] ON [OrdenesServicio] ([IdEquipo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_OrdenesServicio_IdTecnico] ON [OrdenesServicio] ([IdTecnico]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OrdenesServicio_NumeroOrden] ON [OrdenesServicio] ([NumeroOrden]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_Pagos_IdFactura] ON [Pagos] ([IdFactura]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Repuestos_Codigo] ON [Repuestos] ([Codigo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    CREATE INDEX [IX_Repuestos_IdProveedor] ON [Repuestos] ([IdProveedor]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125024956_InitialCreate_SMSTaller'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261125024956_InitialCreate_SMSTaller', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126224013_DavidMigration'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126224013_DavidMigration', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Roles]') AND [c].[name] = N'Nombre');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Roles] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Roles] ALTER COLUMN [Nombre] nvarchar(60) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Roles]') AND [c].[name] = N'Descripcion');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Roles] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [Roles] ALTER COLUMN [Descripcion] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    ALTER TABLE [Roles] ADD [Estado] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    CREATE TABLE [ModulosAgrupados] (
        [IdModuloAgrupado] int NOT NULL IDENTITY,
        [Nombre] nvarchar(80) NOT NULL,
        [Icono] nvarchar(60) NULL,
        [Orden] int NOT NULL,
        [Estado] bit NOT NULL,
        CONSTRAINT [PK_ModulosAgrupados] PRIMARY KEY ([IdModuloAgrupado])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    CREATE TABLE [Modulos] (
        [IdModulo] int NOT NULL IDENTITY,
        [Nombre] nvarchar(80) NOT NULL,
        [Controlador] nvarchar(80) NOT NULL,
        [Accion] nvarchar(80) NOT NULL,
        [Icono] nvarchar(60) NULL,
        [Orden] int NOT NULL,
        [Estado] bit NOT NULL,
        [IdModuloAgrupado] int NOT NULL,
        CONSTRAINT [PK_Modulos] PRIMARY KEY ([IdModulo]),
        CONSTRAINT [FK_Modulos_ModulosAgrupados_IdModuloAgrupado] FOREIGN KEY ([IdModuloAgrupado]) REFERENCES [ModulosAgrupados] ([IdModuloAgrupado]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    CREATE TABLE [RolesModulos] (
        [IdRolModulo] int NOT NULL IDENTITY,
        [IdRol] int NOT NULL,
        [IdModulo] int NOT NULL,
        CONSTRAINT [PK_RolesModulos] PRIMARY KEY ([IdRolModulo]),
        CONSTRAINT [FK_RolesModulos_Modulos_IdModulo] FOREIGN KEY ([IdModulo]) REFERENCES [Modulos] ([IdModulo]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RolesModulos_Roles_IdRol] FOREIGN KEY ([IdRol]) REFERENCES [Roles] ([IdRol]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdEmpleado', N'Apellido', N'ContrasenaHash', N'Correo', N'Especialidad', N'Estado', N'IdRol', N'Nombre', N'Usuario') AND [object_id] = OBJECT_ID(N'[Empleados]'))
        SET IDENTITY_INSERT [Empleados] ON;
    EXEC(N'INSERT INTO [Empleados] ([IdEmpleado], [Apellido], [ContrasenaHash], [Correo], [Especialidad], [Estado], [IdRol], [Nombre], [Usuario])
    VALUES (1, N''Sistema'', N''240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9'', N''admin@smstaller.com'', N''Administración General'', CAST(1 AS bit), 1, N''Administrador'', N''admin'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdEmpleado', N'Apellido', N'ContrasenaHash', N'Correo', N'Especialidad', N'Estado', N'IdRol', N'Nombre', N'Usuario') AND [object_id] = OBJECT_ID(N'[Empleados]'))
        SET IDENTITY_INSERT [Empleados] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdModuloAgrupado', N'Estado', N'Icono', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[ModulosAgrupados]'))
        SET IDENTITY_INSERT [ModulosAgrupados] ON;
    EXEC(N'INSERT INTO [ModulosAgrupados] ([IdModuloAgrupado], [Estado], [Icono], [Nombre], [Orden])
    VALUES (1, CAST(1 AS bit), NULL, N''Seguridad'', 1),
    (2, CAST(1 AS bit), NULL, N''Taller'', 2),
    (3, CAST(1 AS bit), NULL, N''Inventario'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdModuloAgrupado', N'Estado', N'Icono', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[ModulosAgrupados]'))
        SET IDENTITY_INSERT [ModulosAgrupados] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Estado] = CAST(1 AS bit)
    WHERE [IdRol] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Estado] = CAST(1 AS bit)
    WHERE [IdRol] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Estado] = CAST(1 AS bit)
    WHERE [IdRol] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Estado] = CAST(1 AS bit)
    WHERE [IdRol] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdModulo', N'Accion', N'Controlador', N'Estado', N'Icono', N'IdModuloAgrupado', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[Modulos]'))
        SET IDENTITY_INSERT [Modulos] ON;
    EXEC(N'INSERT INTO [Modulos] ([IdModulo], [Accion], [Controlador], [Estado], [Icono], [IdModuloAgrupado], [Nombre], [Orden])
    VALUES (1, N''Index'', N''Roles'', CAST(1 AS bit), NULL, 1, N''Roles y Permisos'', 1),
    (2, N''Index'', N''Empleados'', CAST(1 AS bit), NULL, 1, N''Empleados'', 2),
    (3, N''Index'', N''Clientes'', CAST(1 AS bit), NULL, 2, N''Clientes'', 1),
    (4, N''Index'', N''Ordenes'', CAST(1 AS bit), NULL, 2, N''Órdenes de Servicio'', 2),
    (5, N''Index'', N''Repuestos'', CAST(1 AS bit), NULL, 3, N''Repuestos'', 1),
    (6, N''Index'', N''Proveedores'', CAST(1 AS bit), NULL, 3, N''Proveedores'', 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdModulo', N'Accion', N'Controlador', N'Estado', N'Icono', N'IdModuloAgrupado', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[Modulos]'))
        SET IDENTITY_INSERT [Modulos] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdRolModulo', N'IdModulo', N'IdRol') AND [object_id] = OBJECT_ID(N'[RolesModulos]'))
        SET IDENTITY_INSERT [RolesModulos] ON;
    EXEC(N'INSERT INTO [RolesModulos] ([IdRolModulo], [IdModulo], [IdRol])
    VALUES (1, 1, 1),
    (2, 2, 1),
    (3, 3, 1),
    (4, 4, 1),
    (5, 5, 1),
    (6, 6, 1),
    (7, 3, 2),
    (8, 4, 2),
    (9, 4, 3),
    (10, 5, 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdRolModulo', N'IdModulo', N'IdRol') AND [object_id] = OBJECT_ID(N'[RolesModulos]'))
        SET IDENTITY_INSERT [RolesModulos] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    CREATE INDEX [IX_Modulos_IdModuloAgrupado] ON [Modulos] ([IdModuloAgrupado]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    CREATE INDEX [IX_RolesModulos_IdModulo] ON [RolesModulos] ([IdModulo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RolesModulos_IdRol_IdModulo] ON [RolesModulos] ([IdRol], [IdModulo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201070912_SeguridadModulosRoles'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201070912_SeguridadModulosRoles', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202200059_DiegoOrdenes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202200059_DiegoOrdenes', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203022201_Parte2Davila'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203022201_Parte2Davila', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210222839_modulosfinales'
)
BEGIN
    CREATE TABLE [ServiciosCatalogo] (
        [ServicioId] int NOT NULL IDENTITY,
        [Codigo] nvarchar(25) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Categoria] nvarchar(60) NOT NULL,
        [Descripcion] nvarchar(400) NULL,
        [PrecioBase] decimal(18,2) NOT NULL,
        [TiempoEstimadoHoras] int NOT NULL,
        [Activo] bit NOT NULL,
        [FechaCreacion] datetime2 NOT NULL,
        [FechaActualizacion] datetime2 NULL,
        CONSTRAINT [PK_ServiciosCatalogo] PRIMARY KEY ([ServicioId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210222839_modulosfinales'
)
BEGIN
    CREATE TABLE [ServiciosRealizados] (
        [ServicioRealizadoId] int NOT NULL IDENTITY,
        [OrdenId] int NOT NULL,
        [ServicioId] int NULL,
        [NombreServicio] nvarchar(150) NOT NULL,
        [DetalleEjecucion] nvarchar(400) NULL,
        [TecnicoResponsable] nvarchar(120) NULL,
        [Cantidad] int NOT NULL,
        [HorasEmpleadas] decimal(6,2) NOT NULL,
        [CostoUnitario] decimal(18,2) NOT NULL,
        [Subtotal] decimal(18,2) NOT NULL,
        [FechaRealizacion] datetime2 NOT NULL,
        CONSTRAINT [PK_ServiciosRealizados] PRIMARY KEY ([ServicioRealizadoId]),
        CONSTRAINT [FK_ServiciosRealizados_ServiciosCatalogo_ServicioId] FOREIGN KEY ([ServicioId]) REFERENCES [ServiciosCatalogo] ([ServicioId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210222839_modulosfinales'
)
BEGIN
    CREATE INDEX [IX_ServiciosRealizados_ServicioId] ON [ServiciosRealizados] ([ServicioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210222839_modulosfinales'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210222839_modulosfinales', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210225327_CotizacionesPermisos'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdModulo', N'Accion', N'Controlador', N'Estado', N'Icono', N'IdModuloAgrupado', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[Modulos]'))
        SET IDENTITY_INSERT [Modulos] ON;
    EXEC(N'INSERT INTO [Modulos] ([IdModulo], [Accion], [Controlador], [Estado], [Icono], [IdModuloAgrupado], [Nombre], [Orden])
    VALUES (7, N''Index'', N''Cotizaciones'', CAST(1 AS bit), NULL, 2, N''Cotizaciones'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdModulo', N'Accion', N'Controlador', N'Estado', N'Icono', N'IdModuloAgrupado', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[Modulos]'))
        SET IDENTITY_INSERT [Modulos] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210225327_CotizacionesPermisos'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdRolModulo', N'IdModulo', N'IdRol') AND [object_id] = OBJECT_ID(N'[RolesModulos]'))
        SET IDENTITY_INSERT [RolesModulos] ON;
    EXEC(N'INSERT INTO [RolesModulos] ([IdRolModulo], [IdModulo], [IdRol])
    VALUES (11, 7, 1),
    (12, 7, 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IdRolModulo', N'IdModulo', N'IdRol') AND [object_id] = OBJECT_ID(N'[RolesModulos]'))
        SET IDENTITY_INSERT [RolesModulos] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210225327_CotizacionesPermisos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210225327_CotizacionesPermisos', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215195024_NotasCierre'
)
BEGIN
    ALTER TABLE [OrdenesServicio] ADD [NotasCierre] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215195024_NotasCierre'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215195024_NotasCierre', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE TABLE [Cotizaciones] (
        [IdCotizacion] int NOT NULL IDENTITY,
        [NumeroCotizacion] nvarchar(20) NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [IdCliente] int NOT NULL,
        [IdEquipo] int NULL,
        [Subtotal] decimal(12,2) NOT NULL,
        [Impuesto] decimal(12,2) NOT NULL,
        [Total] decimal(12,2) NOT NULL,
        [VigenciaDias] int NOT NULL,
        [FechaExpiracion] datetime2 NOT NULL,
        [Observaciones] nvarchar(500) NULL,
        [UsuarioCreacion] nvarchar(100) NULL,
        CONSTRAINT [PK_Cotizaciones] PRIMARY KEY ([IdCotizacion]),
        CONSTRAINT [FK_Cotizaciones_Clientes_IdCliente] FOREIGN KEY ([IdCliente]) REFERENCES [Clientes] ([IdCliente]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Cotizaciones_Equipos_IdEquipo] FOREIGN KEY ([IdEquipo]) REFERENCES [Equipos] ([IdEquipo]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE TABLE [LogSistema] (
        [IdLog] int NOT NULL IDENTITY,
        [Fecha] datetime2 NOT NULL,
        [Usuario] nvarchar(120) NOT NULL,
        [Rol] nvarchar(60) NOT NULL,
        [Modulo] nvarchar(60) NOT NULL,
        [Accion] nvarchar(80) NOT NULL,
        [Detalle] nvarchar(500) NOT NULL,
        [IpOrigen] nvarchar(45) NULL,
        CONSTRAINT [PK_LogSistema] PRIMARY KEY ([IdLog])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE TABLE [CotizacionesDetalles] (
        [IdCotizacionDetalle] int NOT NULL IDENTITY,
        [IdCotizacion] int NOT NULL,
        [Descripcion] nvarchar(255) NOT NULL,
        [Cantidad] int NOT NULL,
        [PrecioUnitario] decimal(12,2) NOT NULL,
        [Importe] decimal(12,2) NOT NULL,
        CONSTRAINT [PK_CotizacionesDetalles] PRIMARY KEY ([IdCotizacionDetalle]),
        CONSTRAINT [FK_CotizacionesDetalles_Cotizaciones_IdCotizacion] FOREIGN KEY ([IdCotizacion]) REFERENCES [Cotizaciones] ([IdCotizacion]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN

    IF NOT EXISTS (SELECT 1 FROM [Modulos] WHERE [IdModulo] = 7)
    BEGIN
        SET IDENTITY_INSERT [Modulos] ON;
        INSERT INTO [Modulos] ([IdModulo], [Nombre], [Controlador], [Accion], [Icono], [Orden], [Estado], [IdModuloAgrupado])
        VALUES (7, N'Cotizaciones', N'Cotizaciones', N'Index', NULL, 3, 1, 2);
        SET IDENTITY_INSERT [Modulos] OFF;
    END;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN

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
    END;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE INDEX [IX_Cotizaciones_IdCliente] ON [Cotizaciones] ([IdCliente]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE INDEX [IX_Cotizaciones_IdEquipo] ON [Cotizaciones] ([IdEquipo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cotizaciones_NumeroCotizacion] ON [Cotizaciones] ([NumeroCotizacion]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    CREATE INDEX [IX_CotizacionesDetalles_IdCotizacion] ON [CotizacionesDetalles] ([IdCotizacion]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216223300_CotizacionesPersistencia'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216223300_CotizacionesPersistencia', N'8.0.12');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217032744_PermisosFacturacionBitacora'
)
BEGIN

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
    END;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217032744_PermisosFacturacionBitacora'
)
BEGIN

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
    END;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217032744_PermisosFacturacionBitacora'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217032744_PermisosFacturacionBitacora', N'8.0.12');
END;
GO

COMMIT;
GO



-- ---------------------------------------------------------------------------
-- Tablas huérfanas: DiagnosticosOrden y CostosEstimadosItems pertenecen al
-- modelo EF (están en el snapshot) pero ninguna migración del repositorio las
-- crea (su migración se perdió en un merge: 20261210215346_prueba). Se crean
-- aquí con guardas idempotentes para que la BD nueva coincida con el modelo.
-- ---------------------------------------------------------------------------
IF OBJECT_ID(N'[DiagnosticosOrden]', N'U') IS NULL
BEGIN
    CREATE TABLE [DiagnosticosOrden] (
        [DiagnosticoId] int NOT NULL IDENTITY,
        [CostoManoObra] decimal(18,2) NOT NULL,
        [DiagnosticoTecnico] nvarchar(max) NOT NULL,
        [FechaRegistro] datetime2 NOT NULL,
        [Observaciones] nvarchar(max) NULL,
        [OrdenId] int NOT NULL,
        [TotalEstimado] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_DiagnosticosOrden] PRIMARY KEY ([DiagnosticoId])
    );
END;
GO

IF OBJECT_ID(N'[CostosEstimadosItems]', N'U') IS NULL
BEGIN
    CREATE TABLE [CostosEstimadosItems] (
        [CostoEstimadoItemId] int NOT NULL IDENTITY,
        [Cantidad] int NOT NULL,
        [Concepto] nvarchar(max) NOT NULL,
        [DiagnosticoId] int NOT NULL,
        [PrecioUnitario] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_CostosEstimadosItems] PRIMARY KEY ([CostoEstimadoItemId])
    );

    CREATE INDEX [IX_CostosEstimadosItems_DiagnosticoId]
        ON [CostosEstimadosItems] ([DiagnosticoId]);

    ALTER TABLE [CostosEstimadosItems] WITH CHECK
        ADD CONSTRAINT [FK_CostosEstimadosItems_DiagnosticosOrden_DiagnosticoId]
        FOREIGN KEY ([DiagnosticoId]) REFERENCES [DiagnosticosOrden] ([DiagnosticoId]);
END;
GO

