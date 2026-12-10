using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_Grupo1.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiciosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar, string? categoria, bool soloActivos = false)
        {
            var query = _context.ServiciosCatalogo.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string filtro = buscar.Trim().ToLower();
                query = query.Where(s =>
                    s.Nombre.ToLower().Contains(filtro) ||
                    s.Codigo.ToLower().Contains(filtro) ||
                    (s.Descripcion != null && s.Descripcion.ToLower().Contains(filtro)));
            }

            if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
            {
                query = query.Where(s => s.Categoria == categoria);
            }

            if (soloActivos)
            {
                query = query.Where(s => s.Activo);
            }

            ViewBag.Buscar = buscar;
            ViewBag.Categoria = categoria ?? "Todas";
            ViewBag.SoloActivos = soloActivos;

            var servicios = await query
                .OrderByDescending(s => s.Activo)
                .ThenBy(s => s.Codigo)
                .ToListAsync();

            return View("~/Views/Home/CatalogoServicios.cshtml", servicios);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View("~/Views/Home/FormularioServicio.cshtml", new ServicioCatalogo { Activo = true, TiempoEstimadoHoras = 2 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ServicioCatalogo modelo)
        {
            if (await _context.ServiciosCatalogo.AnyAsync(s => s.Codigo == modelo.Codigo.Trim()))
            {
                ModelState.AddModelError(nameof(modelo.Codigo), "Ya existe un servicio con ese código.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Home/FormularioServicio.cshtml", modelo);
            }

            modelo.Codigo = modelo.Codigo.Trim().ToUpper();
            modelo.Nombre = modelo.Nombre.Trim();
            modelo.Categoria = modelo.Categoria.Trim();
            modelo.Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim();
            modelo.FechaCreacion = DateTime.Now;

            _context.ServiciosCatalogo.Add(modelo);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Servicio '{modelo.Nombre}' registrado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var servicio = await _context.ServiciosCatalogo.FindAsync(id);
            if (servicio == null) return NotFound();

            return View("~/Views/Home/FormularioServicio.cshtml", servicio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ServicioCatalogo modelo)
        {
            if (id != modelo.ServicioId) return BadRequest();

            if (await _context.ServiciosCatalogo.AnyAsync(s => s.Codigo == modelo.Codigo.Trim() && s.ServicioId != id))
            {
                ModelState.AddModelError(nameof(modelo.Codigo), "Ese código ya está en uso por otro servicio.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Home/FormularioServicio.cshtml", modelo);
            }

            var servicioDb = await _context.ServiciosCatalogo.FindAsync(id);
            if (servicioDb == null) return NotFound();

            servicioDb.Codigo = modelo.Codigo.Trim().ToUpper();
            servicioDb.Nombre = modelo.Nombre.Trim();
            servicioDb.Categoria = modelo.Categoria.Trim();
            servicioDb.Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim();
            servicioDb.PrecioBase = modelo.PrecioBase;
            servicioDb.TiempoEstimadoHoras = modelo.TiempoEstimadoHoras;
            servicioDb.Activo = modelo.Activo;
            servicioDb.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Servicio '{servicioDb.Nombre}' actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var servicio = await _context.ServiciosCatalogo.FindAsync(id);
            if (servicio == null) return NotFound();

            servicio.Activo = !servicio.Activo;
            servicio.FechaActualizacion = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Estado actualizado a {(servicio.Activo ? "Activo" : "Inactivo")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
