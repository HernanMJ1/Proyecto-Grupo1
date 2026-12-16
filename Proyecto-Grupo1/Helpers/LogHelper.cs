using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Helpers
{
    public static class LogHelper
    {
        public static async Task RegistrarAsync(
            ApplicationDbContext context,
            HttpContext? httpContext,
            string modulo,
            string accion,
            string detalle)
        {
            try
            {
                var session = httpContext?.Session;
                string usuario = session?.GetString("NombreEmpleado") ?? "Sistema";
                string rol = session?.GetString("NombreRol") ?? "Sin rol";
                string? ip = httpContext?.Connection?.RemoteIpAddress?.ToString();

                var log = new LogSistema
                {
                    Fecha = DateTime.Now,
                    Usuario = usuario,
                    Rol = rol,
                    Modulo = modulo,
                    Accion = accion,
                    Detalle = detalle.Length > 500 ? detalle[..500] : detalle,
                    IpOrigen = ip
                };

                context.LogsSistema.Add(log);
                await context.SaveChangesAsync();
            }
            catch
            {
                // Nunca interrumpe la operación principal si falla la bitácora
            }
        }
    }
}