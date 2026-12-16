using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Documents;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Helpers;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Controllers
{
    // Módulo de Cotizaciones: documento independiente (no es una factura ni sigue
    // el flujo SAR/CAI). Crear está reservado a Administrador y Técnico vía el
    // permiso del módulo; la verificación por código (Consultar) es pública para
    // que cualquiera pueda autenticar una cotización, igual que Consulta de órdenes.
    public class CotizacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CotizacionesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // La configuración del taller se lee desde App_Data/sar_config.json
        // (misma fuente que utiliza Facturación) para los datos de la empresa en el PDF.
        private string ObtenerRutaConfigSar()
        {
            string carpeta = Path.Combine(_env.ContentRootPath, "App_Data");
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            return Path.Combine(carpeta, "sar_config.json");
        }

        private ConfiguracionSarViewModel LeerConfigSar()
        {
            string ruta = ObtenerRutaConfigSar();
            if (!System.IO.File.Exists(ruta))
            {
                return new ConfiguracionSarViewModel();
            }

            string json = System.IO.File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<ConfiguracionSarViewModel>(json) ?? new ConfiguracionSarViewModel();
        }

        // GET: Cotizaciones
        [PermisoAuthorize]
        public IActionResult Index()
        {
            return View();
        }

        // GET: Cotizaciones/Crear (idCliente permite preseleccionar el cliente)
        [PermisoAuthorize]
        public async Task<IActionResult> Crear(int? idCliente)
        {
            var cotizacion = new CotizacionViewModel
            {
                IdCliente = idCliente ?? 0
            };

            CargarListas(cotizacion);
            await CargarRepuestosAsync();
            return View(cotizacion);
        }

        // GET: Cotizaciones/EquiposPorCliente/5 (alimenta el desplegable de equipos vía AJAX)
        [HttpGet]
        [PermisoAuthorize]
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

        // POST: Cotizaciones/Crear (valida, persiste la cotización y descarga el PDF).
        // No emite factura ni participa del flujo SAR: la cotización es independiente.
        [HttpPost]
        [PermisoAuthorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CotizacionViewModel model)
        {
            // 1. Cliente activo y equipo perteneciente al cliente (misma validación de órdenes)
            var cliente = await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == model.IdCliente && c.Estado);

            if (cliente == null)
            {
                ModelState.AddModelError("IdCliente", "Seleccione un cliente válido.");
            }

            Equipo? equipo = null;
            if (model.IdEquipo.HasValue)
            {
                equipo = await _context.Equipos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.IdEquipo == model.IdEquipo.Value
                                           && e.IdCliente == model.IdCliente);

                if (equipo == null)
                {
                    ModelState.AddModelError("IdEquipo",
                        "El equipo seleccionado no pertenece al cliente elegido. Seleccione un equipo del cliente.");
                }
            }

            // 2. Deserializar las líneas enviadas por el formulario (JSON)
            List<CotizacionItemViewModel>? lineas = null;
            if (!string.IsNullOrWhiteSpace(model.LineasJson))
            {
                try
                {
                    lineas = JsonSerializer.Deserialize<List<CotizacionItemViewModel>>(model.LineasJson);
                }
                catch (JsonException)
                {
                    lineas = null;
                }
            }

            if (lineas == null || lineas.Count == 0)
            {
                ModelState.AddModelError("Lineas", "Debe ingresar al menos un concepto a cotizar.");
            }
            else
            {
                foreach (var linea in lineas)
                {
                    linea.Descripcion = (linea.Descripcion ?? string.Empty).Trim();

                    if (string.IsNullOrWhiteSpace(linea.Descripcion) || linea.Descripcion.Length > 255 ||
                        linea.Cantidad < 1 || linea.Cantidad > 9999 || linea.PrecioUnitario < 0)
                    {
                        ModelState.AddModelError("Lineas",
                            "Cada línea debe incluir descripción (máx. 255 caracteres), cantidad entre 1 y 9999 y precio unitario no negativo.");
                        break;
                    }
                }
            }

            // 3. Recalcular los totales en el servidor con la misma fórmula de facturación
            //    (nunca se confía en los valores calculados por el cliente).
            decimal subtotal = lineas?.Sum(l => l.Importe) ?? 0m;

            if (subtotal <= 0)
            {
                ModelState.AddModelError("Subtotal", "El subtotal debe ser mayor a L. 0.00.");
            }

            if (!ModelState.IsValid)
            {
                CargarListas(model);
                await CargarRepuestosAsync();
                return View(model);
            }

            decimal impuesto = Math.Round(subtotal * 0.15m, 2);
            decimal total = Math.Round(subtotal + impuesto, 2);

            // 4. Código único COT-000001 (correlativo por máximo Id, igual que facturación)
            int correlativo = (await _context.Cotizaciones.MaxAsync(c => (int?)c.IdCotizacion) ?? 0) + 1;
            string numeroCotizacion = $"COT-{correlativo:D6}";

            var fecha = DateTime.Now;
            var nuevaCotizacion = new Cotizacion
            {
                NumeroCotizacion = numeroCotizacion,
                Fecha = fecha,
                IdCliente = cliente!.IdCliente,
                IdEquipo = equipo?.IdEquipo,
                Subtotal = subtotal,
                Impuesto = impuesto,
                Total = total,
                VigenciaDias = 3,
                FechaExpiracion = fecha.AddDays(3),
                Observaciones = string.IsNullOrWhiteSpace(model.Observaciones) ? null : model.Observaciones.Trim(),
                UsuarioCreacion = SessionNombreEmpleado(),
                Detalles = lineas!.Select(l => new CotizacionDetalle
                {
                    Descripcion = l.Descripcion,
                    Cantidad = l.Cantidad,
                    PrecioUnitario = l.PrecioUnitario,
                    Importe = l.Importe
                }).ToList()
            };

            try
            {
                _context.Cotizaciones.Add(nuevaCotizacion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "No se pudo generar el código de la cotización, intente nuevamente.");
                CargarListas(model);
                await CargarRepuestosAsync();
                return View(model);
            }

            // Bitácora: la acción no redirige (devuelve el PDF), se registra manualmente.
            await LogHelper.RegistrarAsync(
                _context,
                HttpContext,
                "Cotizaciones",
                "Crear",
                $"Generó la cotización {numeroCotizacion} por L. {total:N2} para el cliente {cliente.Nombre}.");

            // 5. Recargar la cotización ya persistida con sus relaciones (cliente, equipo
            //    y líneas) para que el PDF se genere con los datos completos seleccionados,
            //    igual que en la descarga desde "Consultar cotización".
            var cotizacionParaPdf = await _context.Cotizaciones
                .AsNoTracking()
                .Include(c => c.Cliente)
                .Include(c => c.Equipo)
                .Include(c => c.Detalles)
                .FirstAsync(c => c.IdCotizacion == nuevaCotizacion.IdCotizacion);

            // 6. Generar y devolver el PDF (FileResult con application/pdf)
            byte[] pdf = GenerarPdf(cotizacionParaPdf);

            return File(pdf, "application/pdf", $"{numeroCotizacion}.pdf");
        }

        // GET: Cotizaciones/Consultar — verificación pública por código de cotización.
        [AllowAnonymous]
        public IActionResult Consultar()
        {
            return View(new ConsultaCotizacionViewModel());
        }

        // POST: Cotizaciones/Consultar — busca la cotización y muestra su detalle.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Consultar(ConsultaCotizacionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string codigo = model.NumeroCotizacion.Trim();

            var cotizacion = await _context.Cotizaciones
                .AsNoTracking()
                .Include(c => c.Cliente)
                .Include(c => c.Equipo)
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.NumeroCotizacion == codigo);

            if (cotizacion == null)
            {
                ModelState.AddModelError(nameof(model.NumeroCotizacion),
                    $"No existe ninguna cotización con el código '{codigo}'. Verifique el código emitido.");
                return View(model);
            }

            ViewBag.Cotizacion = cotizacion;
            return View(model);
        }

        // GET: Cotizaciones/DescargarPdf?numero=COT-000001 — descarga desde la consulta.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DescargarPdf(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
            {
                return NotFound();
            }

            var cotizacion = await _context.Cotizaciones
                .AsNoTracking()
                .Include(c => c.Cliente)
                .Include(c => c.Equipo)
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.NumeroCotizacion == numero.Trim());

            if (cotizacion == null)
            {
                return NotFound();
            }

            byte[] pdf = GenerarPdf(cotizacion);
            return File(pdf, "application/pdf", $"{cotizacion.NumeroCotizacion}.pdf");
        }

        private byte[] GenerarPdf(Cotizacion cotizacion)
        {
            return new CotizacionPdf
            {
                ConfigSar = LeerConfigSar(),
                Cotizacion = cotizacion
            }.Generar();
        }

        private string? SessionNombreEmpleado() =>
            HttpContext.Session.GetString("NombreEmpleado");

        private void CargarListas(CotizacionViewModel model)
        {
            ViewBag.IdCliente = new SelectList(
                _context.Clientes.Where(c => c.Estado),
                "IdCliente", "Nombre", model.IdCliente);

            // Sin cliente no se muestran equipos; se cargan vía AJAX al elegir el cliente.
            ViewBag.IdEquipo = model.IdCliente > 0
                ? new SelectList(
                    _context.Equipos
                        .Where(e => e.IdCliente == model.IdCliente)
                        .Select(e => new
                        {
                            e.IdEquipo,
                            Texto = e.Marca + " " + e.Modelo + " (" + e.NumSerie + ")"
                        }),
                    "IdEquipo", "Texto", model.IdEquipo)
                : new SelectList(Enumerable.Empty<object>(), "IdEquipo", "Texto");
        }

        // Repuestos registrados para el desplegable de conceptos de cada línea.
        private async Task CargarRepuestosAsync()
        {
            ViewBag.Repuestos = await _context.Repuestos
                .AsNoTracking()
                .OrderBy(r => r.Nombre)
                .ToListAsync();
        }
    }
}
