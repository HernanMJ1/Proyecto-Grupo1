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

        // GET: Ordenes/Create (idCliente permite preseleccionar el cliente, p. ej. desde la ficha de un cliente)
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

        // GET: Ordenes/EquiposPorCliente/5 (alimenta el desplegable de equipos vía AJAX)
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

        private bool OrdenExists(int id) =>
            _context.OrdenesServicio.Any(e => e.IdOrden == id);

        // El equipo debe existir y pertenecer al cliente seleccionado (además de las validaciones del modelo).
        private async Task ValidarEquipoDelCliente(OrdenServicio orden)
        {
            if (orden.IdCliente <= 0 || orden.IdEquipo <= 0)
            {
                return; // Los [Required] del modelo ya reportan estos casos.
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

            // Solo los equipos del cliente seleccionado; sin cliente no se muestran equipos.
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
        // GET: /Ordenes/CrearCotizacion/1
[HttpGet]
public async Task<IActionResult> CrearCotizacion(int id)
{
    var diagnostico = await _context.DiagnosticosOrden
        .Include(d => d.CostosEstimados)
        .FirstOrDefaultAsync(d => d.OrdenId == id);

    var vm = new CrearCotizacionViewModel
    {
        OrdenId = id,
        DiagnosticoId = diagnostico?.DiagnosticoId,
        DiagnosticoResumen = diagnostico?.DiagnosticoTecnico,
        ManoObra = diagnostico?.CostoManoObra ?? 0,
        Items = diagnostico?.CostosEstimados.Select(c => new CotizacionItemInput
        {
            Concepto = c.Concepto,
            Cantidad = c.Cantidad,
            PrecioUnitario = c.PrecioUnitario
        }).ToList() ?? new List<CotizacionItemInput>()
    };

    return View(vm);
}


public async Task<IActionResult> CrearCotizacion(CrearCotizacionViewModel vm)
{
    if (!ModelState.IsValid)
    {
        return View(vm);
    }

    decimal subtotalRepuestos = 0;
    var detalles = new List<CotizacionDetalle>();

    foreach (var item in vm.Items ?? Enumerable.Empty<CotizacionItemInput>())
    {
        if (!string.IsNullOrWhiteSpace(item.Concepto) && item.Cantidad > 0 && item.PrecioUnitario >= 0)
        {
            var detalle = new CotizacionDetalle
            {
                Concepto = item.Concepto.Trim(),
                Cantidad = item.Cantidad,
                PrecioUnitario = item.PrecioUnitario
            };
            detalles.Add(detalle);
            subtotalRepuestos += item.Cantidad * item.PrecioUnitario;
        }
    }

    decimal totalBruto = subtotalRepuestos + vm.ManoObra;
    decimal descuentoAplicado = Math.Min(vm.Descuento, totalBruto);
    decimal totalFinal = totalBruto - descuentoAplicado;

    int siguienteCorrelativo = await _context.Cotizaciones.CountAsync() + 1;
    string numeroCotizacion = $"COT-{DateTime.Now:yyyy}-{siguienteCorrelativo:D4}";

    var cotizacion = new Cotizacion
    {
        OrdenId = vm.OrdenId,
        DiagnosticoId = vm.DiagnosticoId,
        NumeroCotizacion = numeroCotizacion,
        FechaEmision = DateTime.Now,
        FechaVencimiento = DateTime.Now.AddDays(vm.DiasVigencia),
        Estado = vm.Estado,
        ManoObra = vm.ManoObra,
        SubtotalRepuestos = subtotalRepuestos,
        Descuento = descuentoAplicado,
        TotalCotizacion = totalFinal,
        CondicionesGarantia = string.IsNullOrWhiteSpace(vm.CondicionesGarantia) ? null : vm.CondicionesGarantia.Trim(),
        Detalles = detalles
    };

    _context.Cotizaciones.Add(cotizacion);
    await _context.SaveChangesAsync();

    TempData["GuardadoExito"] = $"Cotización {cotizacion.NumeroCotizacion} creada correctamente.";
    return RedirectToAction(nameof(DetalleCotizacion), new { id = cotizacion.CotizacionId });
}


    public async Task<IActionResult> DetalleCotizacion(int id)
    {
        var cotizacion = await _context.Cotizaciones
            .Include(c => c.Detalles)
            .FirstOrDefaultAsync(c => c.CotizacionId == id);

        if (cotizacion == null)
        {
            return NotFound();
        }

        return View(cotizacion);
    }
// GET: /Ordenes/ResolverCotizacion/1
[HttpGet]
public async Task<IActionResult> ResolverCotizacion(int id)
{
    var cotizacion = await _context.Cotizaciones
        .Include(c => c.Detalles)
        .FirstOrDefaultAsync(c => c.CotizacionId == id);

    if (cotizacion == null)
    {
        return NotFound();
    }

    var vm = new ResolverCotizacionViewModel
    {
        CotizacionId = cotizacion.CotizacionId,
        OrdenId = cotizacion.OrdenId,
        NumeroCotizacion = cotizacion.NumeroCotizacion,
        FechaEmision = cotizacion.FechaEmision,
        FechaVencimiento = cotizacion.FechaVencimiento,
        TotalCotizacion = cotizacion.TotalCotizacion,
        EstadoActual = cotizacion.Estado,
        Detalles = cotizacion.Detalles.ToList(),
        DecisionEstado = cotizacion.Estado == "Rechazada" ? "Rechazada" : "Aprobada",
        RespondidoPor = cotizacion.RespondidoPor ?? string.Empty,
        MotivoRespuesta = cotizacion.MotivoRespuesta
    };

    return View(vm);
}

[ValidateAntiForgeryToken]
public async Task<IActionResult> ResolverCotizacion(ResolverCotizacionViewModel vm)
{
    var cotizacion = await _context.Cotizaciones
        .Include(c => c.Detalles)
        .FirstOrDefaultAsync(c => c.CotizacionId == vm.CotizacionId);

    if (cotizacion == null)
    {
        return NotFound();
    }

    if (vm.DecisionEstado != "Aprobada" && vm.DecisionEstado != "Rechazada")
    {
        ModelState.AddModelError(nameof(vm.DecisionEstado), "Seleccione una decisión válida (Aprobada o Rechazada).");
    }

    if (vm.DecisionEstado == "Rechazada" && string.IsNullOrWhiteSpace(vm.MotivoRespuesta))
    {
        ModelState.AddModelError(nameof(vm.MotivoRespuesta), "Indique el motivo del rechazo para dejar registro.");
    }

    if (!ModelState.IsValid)
    {
        vm.NumeroCotizacion = cotizacion.NumeroCotizacion;
        vm.FechaEmision = cotizacion.FechaEmision;
        vm.FechaVencimiento = cotizacion.FechaVencimiento;
        vm.TotalCotizacion = cotizacion.TotalCotizacion;
        vm.EstadoActual = cotizacion.Estado;
        vm.Detalles = cotizacion.Detalles.ToList();
        return View(vm);
    }

    cotizacion.Estado = vm.DecisionEstado;
    cotizacion.FechaDecision = DateTime.Now;
    cotizacion.RespondidoPor = vm.RespondidoPor.Trim();
    cotizacion.MotivoRespuesta = string.IsNullOrWhiteSpace(vm.MotivoRespuesta) ? null : vm.MotivoRespuesta.Trim();

    await _context.SaveChangesAsync();

    TempData["GuardadoExito"] = $"La cotización {cotizacion.NumeroCotizacion} fue marcada como {cotizacion.Estado}.";
    return RedirectToAction(nameof(DetalleCotizacion), new { id = cotizacion.CotizacionId });
}
    }
}
