using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Helpers;
using Proyecto_Grupo1.Models;
using System.Text.Json;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class FacturacionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FacturacionController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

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
                var porDefecto = new ConfiguracionSarViewModel();
                GuardarConfigSar(porDefecto);
                return porDefecto;
            }

            string json = System.IO.File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<ConfiguracionSarViewModel>(json) ?? new ConfiguracionSarViewModel();
        }

        private void GuardarConfigSar(ConfiguracionSarViewModel config)
        {
            string ruta = ObtenerRutaConfigSar();
            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(ruta, json);
        }

        // GET: Facturacion
        public async Task<IActionResult> Index()
        {
            var configSar = LeerConfigSar();

            var ordenesPorFacturar = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.Tecnico)
                .Where(o => (o.Estado == "Reparado" || o.Estado == "Entregado") && !_context.Facturas.Any(f => f.IdOrden == o.IdOrden))
                .OrderByDescending(o => o.FechaIngreso)
                .ToListAsync();

            var facturasEmitidas = await _context.Facturas
                .Include(f => f.OrdenServicio)
                    .ThenInclude(o => o!.Cliente)
                .Include(f => f.OrdenServicio)
                    .ThenInclude(o => o!.Equipo)
                .Include(f => f.Pagos)
                .OrderByDescending(f => f.Fecha)
                .ToListAsync();

            ViewBag.OrdenesPorFacturar = ordenesPorFacturar;
            ViewBag.ConfigSar = configSar;
            return View(facturasEmitidas);
        }

        // GET: Facturacion/ConfiguracionSar
        public IActionResult ConfiguracionSar()
        {
            var config = LeerConfigSar();
            return View(config);
        }

        // POST: Facturacion/ConfiguracionSar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfiguracionSar(ConfiguracionSarViewModel model)
        {
            if (model.RangoFinal < model.RangoInicial)
            {
                ModelState.AddModelError("RangoFinal", "El rango final no puede ser menor al rango inicial.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            GuardarConfigSar(model);

            await LogHelper.RegistrarAsync(
                _context,
                HttpContext,
                "Configuración SAR",
                "Actualizar Parámetros",
                $"Actualizó CAI ({model.CAI}) con prefijo {model.PrefijoSAR}, rango {model.RangoInicial}-{model.RangoFinal} y fecha límite {model.FechaLimiteEmision:dd/MM/yyyy}"
            );

            TempData["Success"] = "Configuración fiscal SAR actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Facturacion/Crear?idOrden=1
        public async Task<IActionResult> Crear(int idOrden)
        {
            var configSar = LeerConfigSar();

            if (DateTime.Today > configSar.FechaLimiteEmision.Date)
            {
                TempData["Error"] = $"El CAI autorizado venció el {configSar.FechaLimiteEmision:dd/MM/yyyy}. Actualice la Configuración SAR antes de facturar.";
                return RedirectToAction(nameof(Index));
            }

            int siguienteCorrelativo = (await _context.Facturas.MaxAsync(f => (int?)f.IdFactura) ?? 0) + 1;
            if (siguienteCorrelativo > configSar.RangoFinal)
            {
                TempData["Error"] = $"Se alcanzó el límite del rango autorizado ({configSar.RangoFinal}). Actualice la Configuración SAR.";
                return RedirectToAction(nameof(Index));
            }

            var orden = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.DetallesServicio)
                .Include(o => o.DetallesRepuesto)
                .FirstOrDefaultAsync(o => o.IdOrden == idOrden);

            if (orden == null) return NotFound();

            if (orden.Estado != "Reparado" && orden.Estado != "Entregado")
            {
                TempData["Error"] = "Solo se pueden facturar órdenes en estado Reparado o Entregado.";
                return RedirectToAction(nameof(Index));
            }

            if (await _context.Facturas.AnyAsync(f => f.IdOrden == idOrden))
            {
                TempData["Error"] = "Esta orden ya tiene una factura emitida.";
                return RedirectToAction(nameof(Index));
            }

            decimal totalServicios = orden.DetallesServicio?.Sum(d => d.Precio) ?? 0m;
            decimal totalRepuestos = orden.DetallesRepuesto?.Sum(d => d.Precio) ?? 0m;
            decimal subtotalSugerido = totalServicios + totalRepuestos;

            ViewBag.Orden = orden;
            ViewBag.NumeroSAR = $"{configSar.PrefijoSAR}{siguienteCorrelativo:D8}";
            ViewBag.CAI = configSar.CAI;
            ViewBag.FechaLimiteSAR = configSar.FechaLimiteEmision.ToString("dd/MM/yyyy");

            var factura = new Factura
            {
                IdOrden = orden.IdOrden,
                Fecha = DateTime.Now,
                Subtotal = subtotalSugerido,
                Impuesto = Math.Round(subtotalSugerido * 0.15m, 2),
                Total = Math.Round(subtotalSugerido * 1.15m, 2),
                Estado = "Pendiente"
            };

            return View(factura);
        }

        // POST: Facturacion/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Factura factura)
        {
            var configSar = LeerConfigSar();

            if (factura.Subtotal <= 0)
            {
                ModelState.AddModelError("Subtotal", "El subtotal debe ser mayor a L. 0.00.");
            }

            if (!ModelState.IsValid)
            {
                int siguienteCorrelativo = (await _context.Facturas.MaxAsync(f => (int?)f.IdFactura) ?? 0) + 1;

                ViewBag.Orden = await _context.OrdenesServicio
                    .Include(o => o.Cliente)
                    .Include(o => o.Equipo)
                    .FirstOrDefaultAsync(o => o.IdOrden == factura.IdOrden);
                ViewBag.NumeroSAR = $"{configSar.PrefijoSAR}{siguienteCorrelativo:D8}";
                ViewBag.CAI = configSar.CAI;
                ViewBag.FechaLimiteSAR = configSar.FechaLimiteEmision.ToString("dd/MM/yyyy");

                return View(factura);
            }

            factura.Fecha = DateTime.Now;
            factura.Impuesto = Math.Round(factura.Subtotal * 0.15m, 2);
            factura.Total = factura.Subtotal + factura.Impuesto;
            factura.Estado = "Pendiente";

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            string numeroSarGenerado = $"{configSar.PrefijoSAR}{factura.IdFactura:D8}";
            await LogHelper.RegistrarAsync(
                _context,
                HttpContext,
                "Facturación",
                "Emitir Factura SAR",
                $"Emitió factura {numeroSarGenerado} por L. {factura.Total:N2} (Orden #{factura.IdOrden})"
            );

            TempData["Success"] = $"Factura #{factura.IdFactura} generada correctamente.";
            return RedirectToAction(nameof(Comprobante), new { id = factura.IdFactura });
        }

        // GET: Facturacion/Comprobante/5
        public async Task<IActionResult> Comprobante(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.OrdenServicio)
                    .ThenInclude(o => o!.Cliente)
                .Include(f => f.OrdenServicio)
                    .ThenInclude(o => o!.Equipo)
                .Include(f => f.Pagos)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null) return NotFound();

            var configSar = LeerConfigSar();

            ViewBag.NumeroSAR = $"{configSar.PrefijoSAR}{factura.IdFactura:D8}";
            ViewBag.CAI = configSar.CAI;
            ViewBag.FechaLimiteSAR = configSar.FechaLimiteEmision.ToString("dd/MM/yyyy");
            ViewBag.RTNEmpresa = configSar.RTNEmpresa;
            ViewBag.NombreEmpresa = configSar.NombreEmpresa;

            return View(factura);
        }

        // POST: Facturacion/RegistrarPago
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarPago(int idFactura, decimal monto, string metodo, string? referencia)
        {
            var factura = await _context.Facturas
                .Include(f => f.Pagos)
                .FirstOrDefaultAsync(f => f.IdFactura == idFactura);

            if (factura == null) return NotFound();

            decimal totalPagadoPrevio = factura.Pagos.Sum(p => p.Monto);
            decimal saldoPendiente = factura.Total - totalPagadoPrevio;

            if (monto <= 0 || monto > saldoPendiente)
            {
                TempData["Error"] = $"El monto debe ser mayor a 0 y no exceder el saldo pendiente (L. {saldoPendiente:N2}).";
                return RedirectToAction(nameof(Comprobante), new { id = idFactura });
            }

            var pago = new Pago
            {
                IdFactura = idFactura,
                Fecha = DateTime.Now,
                Monto = monto,
                Metodo = metodo,
                Referencia = referencia
            };

            _context.Pagos.Add(pago);

            if (totalPagadoPrevio + monto >= factura.Total)
            {
                factura.Estado = "Pagada";
            }

            await _context.SaveChangesAsync();

            var configSar = LeerConfigSar();
            string numeroSar = $"{configSar.PrefijoSAR}{factura.IdFactura:D8}";
            await LogHelper.RegistrarAsync(
                _context,
                HttpContext,
                "Pagos",
                "Registrar Cobro",
                $"Registró pago de L. {monto:N2} ({metodo}) en factura {numeroSar} — Estado actual: {factura.Estado}"
            );

            TempData["Success"] = "Pago registrado correctamente.";
            return RedirectToAction(nameof(Comprobante), new { id = idFactura });
        }

        // POST: Facturacion/Anular/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null) return NotFound();

            factura.Estado = "Anulada";
            await _context.SaveChangesAsync();

            var configSar = LeerConfigSar();
            string numeroSar = $"{configSar.PrefijoSAR}{factura.IdFactura:D8}";
            await LogHelper.RegistrarAsync(
                _context,
                HttpContext,
                "Facturación",
                "Anular Factura",
                $"Anuló la factura {numeroSar} (Orden #{factura.IdOrden})"
            );

            TempData["Success"] = $"Factura #{id} anulada.";
            return RedirectToAction(nameof(Index));
        }
    }
}