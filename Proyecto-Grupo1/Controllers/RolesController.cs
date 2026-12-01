using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Roles
        public async Task<IActionResult> Index()
        {
            var roles = await _context.Roles
                .Include(r => r.RolModulos)
                .OrderBy(r => r.IdRol)
                .ToListAsync();
            return View(roles);
        }

        // GET: /Roles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Roles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Rol rol)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rol);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Rol creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(rol);
        }

        // GET: /Roles/Permisos/2
        public async Task<IActionResult> Permisos(int? id)
        {
            if (id == null) return NotFound();

            var rol = await _context.Roles
                .Include(r => r.RolModulos)
                .FirstOrDefaultAsync(r => r.IdRol == id);

            if (rol == null) return NotFound();

            // Enviamos todos los módulos agrupados y los IDs ya asignados al rol
            ViewBag.Modulos = await _context.Modulos
                .Include(m => m.ModuloAgrupado)
                .Where(m => m.Estado)
                .OrderBy(m => m.ModuloAgrupado!.Orden)
                .ThenBy(m => m.Orden)
                .ToListAsync();

            ViewBag.ModulosAsignados = rol.RolModulos.Select(rm => rm.IdModulo).ToList();

            return View(rol);
        }

        // POST: /Roles/Permisos/2
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Permisos(int id, int[] modulosSeleccionados)
        {
            var rol = await _context.Roles
                .Include(r => r.RolModulos)
                .FirstOrDefaultAsync(r => r.IdRol == id);

            if (rol == null) return NotFound();

            // Eliminar permisos anteriores del rol
            _context.RolesModulos.RemoveRange(rol.RolModulos);

            // Insertar los nuevos permisos marcados
            if (modulosSeleccionados != null && modulosSeleccionados.Length > 0)
            {
                foreach (int idModulo in modulosSeleccionados)
                {
                    _context.RolesModulos.Add(new RolModulo
                    {
                        IdRol = id,
                        IdModulo = idModulo
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Exito"] = $"Permisos actualizados para el rol '{rol.Nombre}'.";
            return RedirectToAction(nameof(Index));
        }
    }
}