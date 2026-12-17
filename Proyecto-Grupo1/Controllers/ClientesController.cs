using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Controllers
{
    [PermisoAuthorize]
    public class ClientesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Clientes?busqueda=&estado=
        [HttpGet]
        public async Task<IActionResult> Index(string? busqueda, bool? estado)
        {
            IQueryable<Cliente> query = _context.Clientes;

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                string termino = busqueda.Trim();
                query = query.Where(c =>
                    c.Nombre.Contains(termino) ||
                    c.Identidad.Contains(termino) ||
                    c.Telefono.Contains(termino));
            }

            if (estado.HasValue)
            {
                query = query.Where(c => c.Estado == estado.Value);
            }

            ViewData["Busqueda"] = busqueda;
            ViewData["Estado"] = estado;

            var clientes = await query.OrderBy(c => c.Nombre).ToListAsync();
            return View(clientes);
        }

        // GET: Clientes/Details/5 (ficha del cliente + equipos y órdenes asociados)
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .Include(c => c.Equipos)
                .Include(c => c.OrdenesServicio)
                    .ThenInclude(o => o.Equipo)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            cliente.OrdenesServicio = cliente.OrdenesServicio
                .OrderByDescending(o => o.FechaIngreso)
                .ToList();

            return View(cliente);
        }

        // GET: Clientes/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Identidad,Telefono,Correo,Direccion")] Cliente cliente)
        {
            if (await ExisteIdentidad(cliente.Identidad, cliente.IdCliente))
            {
                ModelState.AddModelError("Identidad", "Ya existe un cliente registrado con esa identidad.");
            }

            cliente.Estado = true;

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            TempData["GuardadoExito"] = "Cliente registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Clientes/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("IdCliente,Nombre,Identidad,Telefono,Correo,Direccion")] Cliente cliente)
        {
            if (id != cliente.IdCliente)
            {
                return NotFound();
            }

            if (await ExisteIdentidad(cliente.Identidad, cliente.IdCliente))
            {
                ModelState.AddModelError("Identidad", "Ya existe otro cliente registrado con esa identidad.");
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            var clienteExistente = await _context.Clientes.FindAsync(id);
            if (clienteExistente == null)
            {
                return NotFound();
            }

            // Solo se actualizan los datos personales; Estado y relaciones se conservan.
            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.Identidad = cliente.Identidad;
            clienteExistente.Telefono = cliente.Telefono;
            clienteExistente.Correo = string.IsNullOrWhiteSpace(cliente.Correo) ? null : cliente.Correo.Trim();
            clienteExistente.Direccion = string.IsNullOrWhiteSpace(cliente.Direccion) ? null : cliente.Direccion.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Clientes.AnyAsync(c => c.IdCliente == id))
                {
                    return NotFound();
                }

                throw;
            }

            TempData["GuardadoExito"] = "Cliente actualizado correctamente.";
            return RedirectToAction(nameof(Details), new { id = cliente.IdCliente });
        }

        // GET: Clientes/AgregarEquipo/5 (registrar un equipo del cliente desde su ficha)
        [HttpGet]
        public async Task<IActionResult> AgregarEquipo(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            ViewData["NombreCliente"] = $"{cliente.Nombre} — Identidad {cliente.Identidad}";
            return View(new Equipo { IdCliente = cliente.IdCliente });
        }

        // POST: Clientes/AgregarEquipo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarEquipo(
            [Bind("IdCliente,Tipo,Marca,Modelo,NumSerie,Descripcion")] Equipo equipo)
        {
            var cliente = await _context.Clientes.FindAsync(equipo.IdCliente);
            if (cliente == null)
            {
                return NotFound();
            }

            ViewData["NombreCliente"] = $"{cliente.Nombre} — Identidad {cliente.Identidad}";

            // El modelo tiene índice único en NumSerie: validar antes para no provocar un error 500.
            equipo.NumSerie = equipo.NumSerie?.Trim() ?? string.Empty;
            if (equipo.NumSerie.Length == 0)
            {
                ModelState.AddModelError("NumSerie", "El número de serie es obligatorio.");
            }
            else if (await _context.Equipos.AnyAsync(e => e.NumSerie == equipo.NumSerie))
            {
                ModelState.AddModelError("NumSerie", "Ya existe un equipo registrado con ese número de serie.");
            }

            if (!ModelState.IsValid)
            {
                return View(equipo);
            }

            _context.Equipos.Add(equipo);
            await _context.SaveChangesAsync();

            TempData["GuardadoExito"] = "Equipo registrado correctamente.";
            return RedirectToAction(nameof(Details), new { id = equipo.IdCliente });
        }

        // POST: Clientes/EliminarEquipo/5 (quitar un equipo que el cliente ya no tiene)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarEquipo(int id)
        {
            var equipo = await _context.Equipos
                .FirstOrDefaultAsync(e => e.IdEquipo == id);

            if (equipo == null)
            {
                return NotFound();
            }

            int idCliente = equipo.IdCliente;

            // Las FKs hacia Equipos (OrdenesServicio y Cotizaciones) son Restrict:
            // no se puede borrar un equipo que ya forma parte del historial.
            bool enHistorial = await _context.OrdenesServicio.AnyAsync(o => o.IdEquipo == id)
                || await _context.Cotizaciones.AnyAsync(c => c.IdEquipo == id);

            if (enHistorial)
            {
                TempData["Error"] = "No se puede quitar este equipo: ya tiene órdenes de servicio o cotizaciones asociadas y forma parte del historial.";
                return RedirectToAction(nameof(Details), new { id = idCliente });
            }

            _context.Equipos.Remove(equipo);
            await _context.SaveChangesAsync();

            TempData["GuardadoExito"] = "Equipo quitado del cliente correctamente.";
            return RedirectToAction(nameof(Details), new { id = idCliente });
        }

        // POST: Clientes/CambiarEstado/5 (desactivación lógica, RF02 — nunca borra registros)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            cliente.Estado = !cliente.Estado;
            await _context.SaveChangesAsync();

            TempData["GuardadoExito"] = cliente.Estado
                ? "Cliente activado correctamente."
                : "Cliente desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ExisteIdentidad(string identidad, int idCliente)
        {
            string valor = identidad?.Trim() ?? string.Empty;
            if (valor.Length == 0)
            {
                return false;
            }

            return await _context.Clientes
                .AnyAsync(c => c.Identidad == valor && c.IdCliente != idCliente);
        }
    }
}
