using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Proyecto_Grupo1.Data;

namespace Proyecto_Grupo1.Filters
{
    public class PermisoAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string? _controladorPersonalizado;

        // Si no pasas parámetro, toma automáticamente el nombre del controlador actual
        public PermisoAuthorizeAttribute(string? controlador = null)
        {
            _controladorPersonalizado = controlador;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            int? idEmpleado = session.GetInt32("IdEmpleado");
            int? idRol = session.GetInt32("IdRol");

            // 1. Si no ha iniciado sesión, redirigir al Login
            if (idEmpleado == null || idRol == null)
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            // 2. Obtener el nombre del controlador al que intenta entrar
            string controladorActual = _controladorPersonalizado
                ?? context.RouteData.Values["controller"]?.ToString()
                ?? string.Empty;

            // "Home" siempre es accesible para cualquier usuario logueado
            if (controladorActual.Equals("Home", StringComparison.OrdinalIgnoreCase))
            {
                base.OnActionExecuting(context);
                return;
            }

            // 3. Validar en BD si el IdRol tiene permiso sobre ese controlador
            var db = context.HttpContext.RequestServices.GetService<ApplicationDbContext>();
            if (db != null)
            {
                bool tienePermiso = db.RolesModulos.Any(rm =>
                    rm.IdRol == idRol.Value &&
                    rm.Modulo != null &&
                    rm.Modulo.Estado == true &&
                    rm.Modulo.Controlador.ToLower() == controladorActual.ToLower());

                if (!tienePermiso)
                {
                    // Redirige al Home con un mensaje de alerta si intenta entrar por URL sin permiso
                    if (context.Controller is Controller controller)
                    {
                        controller.TempData["ErrorPermiso"] = $"No tienes permisos para acceder al módulo '{controladorActual}'.";
                    }
                    context.Result = new RedirectToActionResult("Index", "Home", null);
                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}