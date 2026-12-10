using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Documents;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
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
        public IActionResult Index()
        {
            return View();
        }

        // GET: Cotizaciones/Crear (idCliente permite preseleccionar el cliente, p. ej. desde la ficha de un cliente)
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

        // POST: Cotizaciones/Crear (genera el PDF y lo descarga; no se emite factura ni se almacena)
        [HttpPost]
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

            // 4. Generar y devolver el PDF (FileResult con application/pdf)
            var configSar = LeerConfigSar();
            string numeroCotizacion = $"COT-{DateTime.Now:yyyyMMdd-HHmmss}";

            byte[] pdf = new CotizacionPdf
            {
                ConfigSar = configSar,
                NumeroCotizacion = numeroCotizacion,
                Fecha = DateTime.Now,
                Cliente = cliente!,
                Equipo = equipo,
                Lineas = lineas!,
                Subtotal = subtotal,
                Impuesto = impuesto,
                Total = total
            }.Generar();

            return File(pdf, "application/pdf", $"{numeroCotizacion}.pdf");
        }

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
