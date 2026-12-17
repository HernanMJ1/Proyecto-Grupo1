using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<OrdenServicio> OrdenesServicio { get; set; }
        public DbSet<Diagnostico> Diagnosticos { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<DetalleServicio> DetallesServicio { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Repuesto> Repuestos { get; set; }
        public DbSet<DetalleRepuesto> DetallesRepuesto { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<DiagnosticoOrden> DiagnosticosOrden { get; set; }
        public DbSet<CostoEstimadoItem> CostosEstimadosItems { get; set; }
        public DbSet<ModuloAgrupado> ModulosAgrupados { get; set; }
        public DbSet<Modulo> Modulos { get; set; }
        public DbSet<RolModulo> RolesModulos { get; set; }
        public DbSet<ServicioCatalogo> ServiciosCatalogo { get; set; }
        public DbSet<ServicioRealizado> ServiciosRealizados { get; set; }
        public DbSet<LogSistema> LogsSistema { get; set; }
        public DbSet<Cotizacion> Cotizaciones { get; set; }
        public DbSet<CotizacionDetalle> CotizacionesDetalles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Empleado>().HasIndex(e => e.Usuario).IsUnique();
            modelBuilder.Entity<Empleado>().HasIndex(e => e.Correo).IsUnique();
            modelBuilder.Entity<Cliente>().HasIndex(c => c.Identidad).IsUnique();
            modelBuilder.Entity<Equipo>().HasIndex(eq => eq.NumSerie).IsUnique();
            modelBuilder.Entity<OrdenServicio>().HasIndex(o => o.NumeroOrden).IsUnique();
            modelBuilder.Entity<Repuesto>().HasIndex(r => r.Codigo).IsUnique();
            modelBuilder.Entity<Factura>().HasIndex(f => f.IdOrden).IsUnique();
            modelBuilder.Entity<Cotizacion>().HasIndex(c => c.NumeroCotizacion).IsUnique();

            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

          
            modelBuilder.Entity<Rol>().HasData(
                new Rol { IdRol = 1, Nombre = "Administrador", Descripcion = "Gestiona usuarios, roles, inventario, proveedores y reportes" },
                new Rol { IdRol = 2, Nombre = "Recepcionista", Descripcion = "Registra clientes y equipos, crea órdenes, factura y entrega equipos" },
                new Rol { IdRol = 3, Nombre = "Técnico", Descripcion = "Registra diagnósticos, cotizaciones, estado de reparación y repuestos usados" },
                new Rol { IdRol = 4, Nombre = "Cliente", Descripcion = "Consulta el estado de su orden en línea y aprueba o rechaza cotizaciones" }
            );


            // Dato semilla: Empleado Administrador inicial (Usuario: admin | Contraseña: admin123)
            modelBuilder.Entity<Empleado>().HasData(
                new Empleado
                {
                    IdEmpleado = 1,
                    Nombre = "Administrador",
                    Apellido = "Sistema",
                    Correo = "admin@smstaller.com",
                    Usuario = "admin",
                    ContrasenaHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", // SHA256 de "admin123"
                    Especialidad = "Administración General",
                    Estado = true,
                    IdRol = 1
                }
            );

            // Índice único para no asignar el mismo módulo dos veces al mismo rol
            modelBuilder.Entity<RolModulo>()
                .HasIndex(rm => new { rm.IdRol, rm.IdModulo })
                .IsUnique();

            // Datos semilla: Grupos del menú
            modelBuilder.Entity<ModuloAgrupado>().HasData(
                new ModuloAgrupado { IdModuloAgrupado = 1, Nombre = "Seguridad", Orden = 1, Estado = true },
                new ModuloAgrupado { IdModuloAgrupado = 2, Nombre = "Taller", Orden = 2, Estado = true },
                new ModuloAgrupado { IdModuloAgrupado = 3, Nombre = "Inventario", Orden = 3, Estado = true }
            );

            // Datos semilla: Módulos (Controladores)
            modelBuilder.Entity<Modulo>().HasData(
                new Modulo { IdModulo = 1, Nombre = "Roles y Permisos", Controlador = "Roles", Accion = "Index", Orden = 1, Estado = true, IdModuloAgrupado = 1 },
                new Modulo { IdModulo = 2, Nombre = "Empleados", Controlador = "Empleados", Accion = "Index", Orden = 2, Estado = true, IdModuloAgrupado = 1 },
                new Modulo { IdModulo = 3, Nombre = "Clientes", Controlador = "Clientes", Accion = "Index", Orden = 1, Estado = true, IdModuloAgrupado = 2 },
                new Modulo { IdModulo = 4, Nombre = "Órdenes de Servicio", Controlador = "Ordenes", Accion = "Index", Orden = 2, Estado = true, IdModuloAgrupado = 2 },
                new Modulo { IdModulo = 5, Nombre = "Repuestos", Controlador = "Repuestos", Accion = "Index", Orden = 1, Estado = true, IdModuloAgrupado = 3 },
                new Modulo { IdModulo = 6, Nombre = "Proveedores", Controlador = "Proveedores", Accion = "Index", Orden = 2, Estado = true, IdModuloAgrupado = 3 },
                new Modulo { IdModulo = 7, Nombre = "Cotizaciones", Controlador = "Cotizaciones", Accion = "Index", Orden = 3, Estado = true, IdModuloAgrupado = 2 },
                // Facturación (grupo Taller) y Bitácora (grupo Seguridad): sus filas
                // nunca llegaron a la BD tras los merges, por lo que el Home no pintaba
                // la tarjeta y [PermisoAuthorize] bloqueaba el acceso directo por URL.
                new Modulo { IdModulo = 8, Nombre = "Facturación y Pagos", Controlador = "Facturacion", Accion = "Index", Orden = 4, Estado = true, IdModuloAgrupado = 2 },
                new Modulo { IdModulo = 9, Nombre = "Bitácora del sistema", Controlador = "Logs", Accion = "Index", Orden = 3, Estado = true, IdModuloAgrupado = 1 }
            );

            // Datos semilla: Permisos iniciales por Rol
            modelBuilder.Entity<RolModulo>().HasData(
                // Administrador (1) -> Acceso total
                new RolModulo { IdRolModulo = 1, IdRol = 1, IdModulo = 1 },
                new RolModulo { IdRolModulo = 2, IdRol = 1, IdModulo = 2 },
                new RolModulo { IdRolModulo = 3, IdRol = 1, IdModulo = 3 },
                new RolModulo { IdRolModulo = 4, IdRol = 1, IdModulo = 4 },
                new RolModulo { IdRolModulo = 5, IdRol = 1, IdModulo = 5 },
                new RolModulo { IdRolModulo = 6, IdRol = 1, IdModulo = 6 },
                // Recepcionista (2) -> Clientes y Órdenes
                new RolModulo { IdRolModulo = 7, IdRol = 2, IdModulo = 3 },
                new RolModulo { IdRolModulo = 8, IdRol = 2, IdModulo = 4 },
                // Técnico (3) -> Órdenes y Repuestos
                new RolModulo { IdRolModulo = 9, IdRol = 3, IdModulo = 4 },
                new RolModulo { IdRolModulo = 10, IdRol = 3, IdModulo = 5 },
                // Cotizaciones (7) -> Administrador (1) y Técnico (3)
                new RolModulo { IdRolModulo = 11, IdRol = 1, IdModulo = 7 },
                new RolModulo { IdRolModulo = 12, IdRol = 3, IdModulo = 7 },
                // Facturación (8) -> Administrador (1) y Recepcionista (2)
                new RolModulo { IdRolModulo = 13, IdRol = 1, IdModulo = 8 },
                new RolModulo { IdRolModulo = 14, IdRol = 2, IdModulo = 8 },
                // Bitácora (9) -> solo Administrador (1)
                new RolModulo { IdRolModulo = 15, IdRol = 1, IdModulo = 9 }
            );
        }

    }
}
