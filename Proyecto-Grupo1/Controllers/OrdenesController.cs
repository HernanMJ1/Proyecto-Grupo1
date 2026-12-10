using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class OrdenesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdenesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ordenes
        public async Task<IActionResult> Index()
        {
            var ordenes = _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.Tecnico)
                .AsNoTracking()
                .OrderByDescending(o => o.FechaIngreso);
            return View(await ordenes.ToListAsync());
        }

        // GET: Ordenes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var orden = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.Tecnico)
                .FirstOrDefaultAsync(m => m.IdOrden == id);

            if (orden == null) return NotFound();
            return View(orden);
        }

        // GET: Ordenes/Create
        public IActionResult Create(int? idCliente)
        {
            var orden = new OrdenServicio
            {
                NumeroOrden = "OS-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(100, 999),
                FechaIngreso = DateTime.Now
            };

            if (idCliente.HasValue)
            {
                orden.IdCliente = idCliente.Value;
            }

            CargarListas(orden);
            return View(orden);
        }

        // GET: Ordenes/EquiposPorCliente/5
        [HttpGet]
        public async Task<IActionResult> EquiposPorCliente(int idCliente)
        {
            if (!await _context.Clientes.AnyAsync(c => c.IdCliente == idCliente))
            {
                return NotFound();
            }

            var equipos = await _context.Equipos
                .Where(e => e.IdCliente == idCliente)
                .OrderBy(e => e.Marca)
                .ThenBy(e => e.Modelo)
                .Select(e => new
                {
                    idEquipo = e.IdEquipo,
                    texto = e.Marca + " " + e.Modelo + " (" + e.NumSerie + ")"
                })
                .ToListAsync();

            return Json(equipos);
        }

        // POST: Ordenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("NumeroOrden,IdCliente,IdEquipo,IdTecnico,ProblemaReportado,AccesoriosRecibidos,FechaEntregaEstimada")] OrdenServicio orden)
        {
            await ValidarEquipoDelCliente(orden);

            if (ModelState.IsValid)
            {
                orden.FechaIngreso = DateTime.Now;
                orden.Estado = "Recibido";

                _context.Add(orden);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            CargarListas(orden);
            return View(orden);
        }

        // GET: Ordenes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var orden = await _context.OrdenesServicio.FindAsync(id);
            if (orden == null) return NotFound();

            CargarListas(orden);
            return View(orden);
        }

        // POST: Ordenes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("IdOrden,NumeroOrden,FechaIngreso,FechaEntregaEstimada,FechaEntregaReal,ProblemaReportado,Estado,AccesoriosRecibidos,IdCliente,IdEquipo,IdTecnico")] OrdenServicio orden)
        {
            if (id != orden.IdOrden) return NotFound();

            await ValidarEquipoDelCliente(orden);

            if (ModelState.IsValid)
            {
                try
                {
                    if (orden.Estado == "Entregado" && orden.FechaEntregaReal == null)
                        orden.FechaEntregaReal = DateTime.Now;

                    _context.Update(orden);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdenExists(orden.IdOrden)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarListas(orden);
            return View(orden);
        }

        // GET: Ordenes/CambiarEstado/5
        public async Task<IActionResult> CambiarEstado(int? id)
        {
            if (id == null) return NotFound();

            var ordenServicio = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.Tecnico)
                .FirstOrDefaultAsync(m => m.IdOrden == id);

            if (ordenServicio == null) return NotFound();

            ViewBag.EstadosList = new SelectList(
                new[] { "Recibido", "En Diagnóstico", "En Reparación", "Reparado", "Entregado", "Cancelado" },
                ordenServicio.Estado);

            return View(ordenServicio);
        }

        // POST: Ordenes/CambiarEstado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado, string? notasTecnicas)
        {
            var ordenServicio = await _context.OrdenesServicio.FindAsync(id);
            if (ordenServicio == null) return NotFound();

            ordenServicio.Estado = nuevoEstado;

            if (!string.IsNullOrWhiteSpace(notasTecnicas))
            {
                string timestamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                ordenServicio.ProblemaReportado += $"\n[{timestamp} - Estado: {nuevoEstado}] {notasTecnicas.Trim()}";
            }

            if (nuevoEstado == "Entregado" && ordenServicio.FechaEntregaReal == null)
            {
                ordenServicio.FechaEntregaReal = DateTime.Now;
            }

            _context.Update(ordenServicio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool OrdenExists(int id) =>
            _context.OrdenesServicio.Any(e => e.IdOrden == id);

        private async Task ValidarEquipoDelCliente(OrdenServicio orden)
        {
            if (orden.IdCliente <= 0 || orden.IdEquipo <= 0)
            {
                return;
            }

            bool pertenece = await _context.Equipos
                .AnyAsync(e => e.IdEquipo == orden.IdEquipo && e.IdCliente == orden.IdCliente);

            if (!pertenece)
            {
                ModelState.AddModelError("IdEquipo",
                    "El equipo seleccionado no pertenece al cliente elegido. Seleccione un equipo del cliente.");
            }
        }

        private void CargarListas(OrdenServicio orden)
        {
            ViewBag.IdCliente = new SelectList(
                _context.Clientes.Where(c => c.Estado),
                "IdCliente", "Nombre", orden.IdCliente);

            ViewBag.IdEquipo = orden.IdCliente > 0
                ? new SelectList(
                    _context.Equipos
                        .Where(e => e.IdCliente == orden.IdCliente)
                        .Select(e => new
                        {
                            e.IdEquipo,
                            Texto = e.Marca + " " + e.Modelo + " (" + e.NumSerie + ")"
                        }),
                    "IdEquipo", "Texto", orden.IdEquipo)
                : new SelectList(Enumerable.Empty<object>(), "IdEquipo", "Texto");

            ViewBag.IdTecnico = new SelectList(
                _context.Empleados.Where(e => e.Estado).Select(e => new
                {
                    e.IdEmpleado,
                    Texto = e.Nombre + " " + e.Apellido
                }),
                "IdEmpleado", "Texto", orden.IdTecnico);

            ViewBag.EstadosList = new SelectList(
                new[] { "Recibido", "En Diagnóstico", "En Reparación", "Reparado", "Entregado", "Cancelado" },
                orden.Estado);
        }
    }
}