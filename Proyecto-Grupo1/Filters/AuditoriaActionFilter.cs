using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Helpers;

namespace Proyecto_Grupo1.Filters
{
    public class AuditoriaActionFilter : IAsyncActionFilter
    {
        private readonly ApplicationDbContext _context;

        public AuditoriaActionFilter(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            string metodoHttp = httpContext.Request.Method;
            string controlador = context.RouteData.Values["controller"]?.ToString() ?? "";
            string accion = context.RouteData.Values["action"]?.ToString() ?? "";

            // Si es CerrarSesion (suele ser GET), capturamos los datos ANTES de que se limpie la sesión
            string usuarioAntes = httpContext.Session.GetString("NombreEmpleado") ?? "Invitado";
            string rolAntes = httpContext.Session.GetString("NombreRol") ?? "Sin rol";

            // Ejecuta la acción real del controlador
            var resultContext = await next();

            // Si ocurrió una excepción no controlada, no registramos éxito
            if (resultContext.Exception != null && !resultContext.ExceptionHandled)
                return;

            // Caso especial: Cierre de sesión (GET o POST)
            if (controlador.Equals("Login", StringComparison.OrdinalIgnoreCase) &&
                accion.Equals("CerrarSesion", StringComparison.OrdinalIgnoreCase))
            {
                httpContext.Session.SetString("NombreEmpleado", usuarioAntes);
                httpContext.Session.SetString("NombreRol", rolAntes);
                await LogHelper.RegistrarAsync(_context, httpContext, "Autenticación", "Cerrar Sesión",
                    $"El usuario {usuarioAntes} cerró sesión en el sistema.");
                httpContext.Session.Clear();
                return;
            }

            // Ignoramos consultas GET normales y evitamos duplicar Facturacion (que ya tiene logs detallados)
            if (!HttpMethods.IsPost(metodoHttp) ||
                controlador.Equals("Facturacion", StringComparison.OrdinalIgnoreCase))
                return;

            // Solo registramos si la operación POST terminó en redirección (éxito) o respuesta OK
            bool esExito = resultContext.Result is RedirectToActionResult
                        || resultContext.Result is RedirectResult
                        || resultContext.Result is OkObjectResult
                        || resultContext.Result is OkResult;

            if (!esExito) return;

            // Caso especial: Inicio de sesión exitoso (la sesión ya fue cargada por LoginController)
            if (controlador.Equals("Login", StringComparison.OrdinalIgnoreCase))
            {
                string usuarioLogueado = httpContext.Session.GetString("NombreEmpleado") ?? "Usuario";
                await LogHelper.RegistrarAsync(_context, httpContext, "Autenticación", "Inicio de Sesión",
                    $"El usuario {usuarioLogueado} inició sesión correctamente.");
                return;
            }

            // Para cualquier otro módulo (Clientes, Ordenes, Repuestos, Proveedores, Empleados, Roles)
            string idRegistro = context.RouteData.Values["id"]?.ToString()
                             ?? (httpContext.Request.HasFormContentType ? httpContext.Request.Form["id"].ToString() : "");

            string detalle = string.IsNullOrWhiteSpace(idRegistro)
                ? $"Ejecutó la acción '{accion}' en el módulo {controlador}."
                : $"Ejecutó la acción '{accion}' sobre el registro #{idRegistro} en {controlador}.";

            await LogHelper.RegistrarAsync(_context, httpContext, controlador, accion, detalle);
        }
    }
}