using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class LogsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? modulo, string? usuario, DateTime? desde, DateTime? hasta)
        {
            var query = _context.LogsSistema.AsQueryable();

            if (!string.IsNullOrWhiteSpace(modulo))
                query = query.Where(l => l.Modulo == modulo);

            if (!string.IsNullOrWhiteSpace(usuario))
                query = query.Where(l => l.Usuario.Contains(usuario));

            if (desde.HasValue)
                query = query.Where(l => l.Fecha >= desde.Value.Date);

            if (hasta.HasValue)
                query = query.Where(l => l.Fecha < hasta.Value.Date.AddDays(1));

            ViewBag.ModulosLista = await _context.LogsSistema
                .Select(l => l.Modulo)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();

            ViewBag.ModuloSeleccionado = modulo;
            ViewBag.UsuarioFiltro = usuario;
            ViewBag.DesdeFiltro = desde?.ToString("yyyy-MM-dd");
            ViewBag.HastaFiltro = hasta?.ToString("yyyy-MM-dd");

            var logs = await query
                .OrderByDescending(l => l.Fecha)
                .Take(200)
                .ToListAsync();

            return View(logs);
        }
    }
}