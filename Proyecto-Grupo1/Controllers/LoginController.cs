using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using System.Security.Cryptography;
using System.Text;

namespace Proyecto_Grupo1.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Login/Index
        [HttpGet]
        public IActionResult Index()
        {
            // Si ya hay una sesión activa, redirige directo al inicio
            if (HttpContext.Session.GetInt32("IdEmpleado") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Login/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Debe ingresar su usuario y contraseña.";
                return View();
            }

            string hashIngresado = ConvertirASha256(contrasena);

            // Busca en la tabla Empleados (permite entrar con Usuario o Correo)
            var empleado = await _context.Empleados
                .Include(e => e.Rol)
                .FirstOrDefaultAsync(e =>
                    (e.Usuario == usuario || e.Correo == usuario) &&
                    e.ContrasenaHash == hashIngresado &&
                    e.Estado == true);

            if (empleado == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos, o cuenta inactiva.";
                return View();
            }

            // Guardar datos del empleado logueado en la Sesión
            HttpContext.Session.SetInt32("IdEmpleado", empleado.IdEmpleado);
            HttpContext.Session.SetInt32("IdRol", empleado.IdRol);
            HttpContext.Session.SetString("NombreEmpleado", $"{empleado.Nombre} {empleado.Apellido}");
            HttpContext.Session.SetString("NombreRol", empleado.Rol?.Nombre ?? "Sin Rol");

            return RedirectToAction("Index", "Home");
        }

        // GET: /Login/CerrarSesion
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

        // Método auxiliar para encriptar en SHA256 (coincide con el admin123 semilla)
        private static string ConvertirASha256(string texto)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}