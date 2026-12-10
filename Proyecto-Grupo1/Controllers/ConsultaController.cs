using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;

namespace Proyecto_Grupo1.Controllers
{
    public class ConsultaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConsultaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Consulta
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        // GET: Consulta/BuscarOrden?numeroOrden=OS-...
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> BuscarOrden(string numeroOrden)
        {
            if (string.IsNullOrWhiteSpace(numeroOrden))
            {
                return BadRequest(new { mensaje = "Por favor, ingrese un número de orden válido." });
            }

            string codigo = numeroOrden.Trim();

            var orden = await _context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.NumeroOrden == codigo);

            if (orden == null)
            {
                return NotFound(new { mensaje = $"No se encontró ninguna orden con el número '{codigo}'." });
            }

            var (progreso, colorBarra) = (orden.Estado ?? string.Empty) switch
            {
                "Recibido" => (20, "bg-primary"),
                "En Diagnóstico" => (40, "bg-primary"),
                "En Reparación" => (70, "bg-warning text-dark"),
                "Reparado" => (90, "bg-info text-dark"),
                "Entregado" => (100, "bg-success"),
                "Cancelado" => (0, "bg-danger"),
                _ => (10, "bg-secondary")
            };

            return Ok(new
            {
                numeroOrden = orden.NumeroOrden,
                estado = orden.Estado ?? "Sin estado",
                progreso,
                colorBarra,
                cliente = orden.Cliente?.Nombre ?? "Cliente",
                equipo = orden.Equipo != null
                    ? $"{orden.Equipo.Marca} {orden.Equipo.Modelo}"
                    : "Equipo no especificado",
                fechaIngreso = orden.FechaIngreso.ToString("dd/MM/yyyy"),
                fechaEntregaEstimada = orden.FechaEntregaEstimada?.ToString("dd/MM/yyyy") ?? "Por definir",
                fechaEntregaReal = orden.FechaEntregaReal?.ToString("dd/MM/yyyy HH:mm")
            });
        }
    }
}