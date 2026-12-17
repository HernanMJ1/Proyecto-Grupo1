using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;
using System.Net;
using System.Net.Mail;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class OrdenesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public OrdenesController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var ordenes = _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.Tecnico)
                .Where(o => o.Estado != "Entregado")
                .AsNoTracking()
                .OrderByDescending(o => o.FechaIngreso);

            return View(await ordenes.ToListAsync());
        }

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

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var orden = await _context.OrdenesServicio.FindAsync(id);
            if (orden == null) return NotFound();

            CargarListas(orden);
            return View(orden);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("IdOrden,NumeroOrden,FechaIngreso,FechaEntregaEstimada,FechaEntregaReal,ProblemaReportado,NotasCierre,Estado,AccesoriosRecibidos,IdCliente,IdEquipo,IdTecnico")] OrdenServicio orden)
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

        [HttpGet]
        public async Task<IActionResult> CambiarEstado(int? id)
        {
            if (id == null) return NotFound();

            var ordenServicio = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.Tecnico)
                .Include(o => o.DetallesRepuesto!)
                    .ThenInclude(d => d.Repuesto)
                .FirstOrDefaultAsync(m => m.IdOrden == id);

            if (ordenServicio == null) return NotFound();

            ViewBag.EstadosList = new SelectList(
                new[] { "Recibido", "En Diagnóstico", "En Reparación", "Reparado", "Entregado", "Cancelado" },
                ordenServicio.Estado);

            ViewBag.RepuestosList = await _context.Repuestos
                .Where(r => r.Stock > 0)
                .OrderBy(r => r.Nombre)
                .Select(r => new
                {
                    r.IdRepuesto,
                    Texto = $"{r.Codigo} - {r.Nombre} (Stock: {r.Stock} | L. {r.PrecioVenta:N2})"
                })
                .ToListAsync();

            return View(ordenServicio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(
            int id,
            string nuevoEstado,
            string? notasTecnicas,
            int? idRepuesto,
            int cantidad = 1)
        {
            var ordenServicio = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .FirstOrDefaultAsync(o => o.IdOrden == id);

            if (ordenServicio == null) return NotFound();

            // Si se seleccionó un repuesto en Reparado/Entregado, validar stock y descontar
            if ((nuevoEstado == "Reparado" || nuevoEstado == "Entregado") && idRepuesto.HasValue && idRepuesto.Value > 0)
            {
                if (cantidad < 1) cantidad = 1;

                var repuesto = await _context.Repuestos.FindAsync(idRepuesto.Value);
                if (repuesto == null)
                {
                    TempData["Error"] = "El repuesto seleccionado no existe.";
                    return RedirectToAction(nameof(CambiarEstado), new { id });
                }

                if (repuesto.Stock < cantidad)
                {
                    TempData["Error"] = $"Stock insuficiente para '{repuesto.Nombre}'. Disponible: {repuesto.Stock}, solicitado: {cantidad}.";
                    return RedirectToAction(nameof(CambiarEstado), new { id });
                }

                // Registrar el repuesto utilizado en la orden (Facturación lo suma automáticamente)
                var detalle = new DetalleRepuesto
                {
                    IdOrden = ordenServicio.IdOrden,
                    IdRepuesto = repuesto.IdRepuesto,
                    Cantidad = cantidad,
                    Precio = repuesto.PrecioVenta * cantidad
                };
                _context.DetallesRepuesto.Add(detalle);

                // Descontar automáticamente del inventario
                repuesto.Stock -= cantidad;
                _context.Update(repuesto);

                // Nota automática en el historial de la orden
                string tsRep = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                ordenServicio.ProblemaReportado += $"\n[{tsRep} - Repuesto usado] {cantidad}x {repuesto.Nombre} (L. {detalle.Precio:N2})";
            }

            ordenServicio.Estado = nuevoEstado;

            if (!string.IsNullOrWhiteSpace(notasTecnicas))
            {
                string notaLimpia = notasTecnicas.Trim();
                string timestamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                if (nuevoEstado == "Reparado" || nuevoEstado == "Entregado")
                {
                    ordenServicio.NotasCierre = notaLimpia;
                    ordenServicio.ProblemaReportado += $"\n[{timestamp} - Cierre ({nuevoEstado})] {notaLimpia}";
                }
                else
                {
                    ordenServicio.ProblemaReportado += $"\n[{timestamp} - Estado: {nuevoEstado}] {notaLimpia}";
                }
            }

            if (nuevoEstado == "Entregado" && ordenServicio.FechaEntregaReal == null)
            {
                ordenServicio.FechaEntregaReal = DateTime.Now;
            }

            _context.Update(ordenServicio);
            await _context.SaveChangesAsync();

            if (nuevoEstado == "Reparado")
            {
                await EnviarCorreoOrdenReparada(ordenServicio, notasTecnicas);
            }

            return RedirectToAction(nameof(Index));
        }
        private async Task EnviarCorreoOrdenReparada(OrdenServicio orden, string? notasTecnicas)
        {
            string? correoCliente = orden.Cliente?.Correo;
            if (string.IsNullOrWhiteSpace(correoCliente))
            {
                return;
            }

            string? host = _configuration["EmailSettings:Host"];
            string? username = _configuration["EmailSettings:Username"];
            string? password = _configuration["EmailSettings:Password"];
            string remitente = _configuration["EmailSettings:Remitente"] ?? username ?? "no-reply@smstaller.local";
            int port = int.TryParse(_configuration["EmailSettings:Port"], out int parsedPort) ? parsedPort : 2525;
            bool enableSsl = bool.TryParse(_configuration["EmailSettings:EnableSsl"], out bool parsedSsl) ? parsedSsl : true;

            if (string.IsNullOrWhiteSpace(host))
            {
                return;
            }

            try
            {
                string equipoTexto = orden.Equipo != null
                    ? $"{orden.Equipo.Marca} {orden.Equipo.Modelo} ({orden.Equipo.NumSerie})"
                    : "Equipo";

                string notaFinal = !string.IsNullOrWhiteSpace(notasTecnicas)
                    ? notasTecnicas.Trim()
                    : (orden.NotasCierre ?? "");

                string cuerpo = $@"Hola {orden.Cliente?.Nombre ?? "Cliente"},

Tu orden de servicio {orden.NumeroOrden} correspondiente al equipo {equipoTexto} ha cambiado a estado: Reparado.

{(string.IsNullOrWhiteSpace(notaFinal) ? "" : $"Notas de cierre: {notaFinal}\n\n")}Puedes consultar el estado de tu orden en línea o pasar a recoger tu equipo en el taller.

Saludos,
SMS-Taller";

                using var message = new MailMessage(remitente, correoCliente)
                {
                    Subject = $"Orden {orden.NumeroOrden} Reparada - SMS-Taller",
                    Body = cuerpo
                };

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = enableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };

                if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
                {
                    client.Credentials = new NetworkCredential(username, password);
                }

                await client.SendMailAsync(message);
            }
            catch
            {
            }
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

            // Solo empleados con rol Técnico: el resto de roles no debe aparecer
            // en el desplegable de asignación. Si la orden ya tiene asignado un
            // técnico distinto (datos antiguos), se conserva en la lista para no
            // cambiarlo en silencio al guardar.
            ViewBag.IdTecnico = new SelectList(
                _context.Empleados
                    .Where(e => e.Estado &&
                        ((e.Rol != null && e.Rol.Nombre == "Técnico") ||
                         e.IdEmpleado == orden.IdTecnico))
                    .Select(e => new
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
