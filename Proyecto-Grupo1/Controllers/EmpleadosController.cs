using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;
using System.Security.Cryptography;
using System.Text;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class EmpleadosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmpleadosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Empleados
        public async Task<IActionResult> Index()
        {
            var empleados = await _context.Empleados
                .Include(e => e.Rol)
                .OrderBy(e => e.Nombre)
                .ToListAsync();
            return View(empleados);
        }

        // GET: /Empleados/Create
        public IActionResult Create()
        {
            ViewData["IdRol"] = new SelectList(_context.Roles.Where(r => r.Estado), "IdRol", "Nombre");
            return View();
        }

        // POST: /Empleados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empleado empleado, string contrasenaPlana)
        {
            // Quitamos ContrasenaHash de la validación inicial porque viene como contrasenaPlana
            ModelState.Remove("ContrasenaHash");

            if (string.IsNullOrWhiteSpace(contrasenaPlana))
            {
                ModelState.AddModelError("ContrasenaHash", "La contraseña es obligatoria.");
            }

            if (await _context.Empleados.AnyAsync(e => e.Usuario == empleado.Usuario))
            {
                ModelState.AddModelError("Usuario", "Ese nombre de usuario ya está registrado.");
            }

            if (await _context.Empleados.AnyAsync(e => e.Correo == empleado.Correo))
            {
                ModelState.AddModelError("Correo", "Ese correo electrónico ya está registrado.");
            }

            if (ModelState.IsValid)
            {
                empleado.ContrasenaHash = ConvertirASha256(contrasenaPlana);
                _context.Add(empleado);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Empleado registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdRol"] = new SelectList(_context.Roles.Where(r => r.Estado), "IdRol", "Nombre", empleado.IdRol);
            return View(empleado);
        }

        // GET: /Empleados/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();

            ViewData["IdRol"] = new SelectList(_context.Roles.Where(r => r.Estado), "IdRol", "Nombre", empleado.IdRol);
            return View(empleado);
        }

        // POST: /Empleados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Empleado empleado, string? nuevaContrasena)
        {
            if (id != empleado.IdEmpleado) return NotFound();

            ModelState.Remove("ContrasenaHash");

            if (await _context.Empleados.AnyAsync(e => e.Usuario == empleado.Usuario && e.IdEmpleado != id))
            {
                ModelState.AddModelError("Usuario", "Ese nombre de usuario ya está en uso por otro empleado.");
            }

            if (await _context.Empleados.AnyAsync(e => e.Correo == empleado.Correo && e.IdEmpleado != id))
            {
                ModelState.AddModelError("Correo", "Ese correo electrónico ya está en uso por otro empleado.");
            }

            if (ModelState.IsValid)
            {
                var empleadoDb = await _context.Empleados.FindAsync(id);
                if (empleadoDb == null) return NotFound();

                empleadoDb.Nombre = empleado.Nombre;
                empleadoDb.Apellido = empleado.Apellido;
                empleadoDb.Correo = empleado.Correo;
                empleadoDb.Usuario = empleado.Usuario;
                empleadoDb.Especialidad = empleado.Especialidad;
                empleadoDb.IdRol = empleado.IdRol;
                empleadoDb.Estado = empleado.Estado;

                // Solo actualiza la contraseña si se escribió una nueva
                if (!string.IsNullOrWhiteSpace(nuevaContrasena))
                {
                    empleadoDb.ContrasenaHash = ConvertirASha256(nuevaContrasena);
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "Empleado actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdRol"] = new SelectList(_context.Roles.Where(r => r.Estado), "IdRol", "Nombre", empleado.IdRol);
            return View(empleado);
        }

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