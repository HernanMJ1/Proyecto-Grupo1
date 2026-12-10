using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using Proyecto_Grupo1.Filters;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.Controllers;


[PermisoAuthorize]
public class RepuestosController : Controller
{
    private const string MensajeCodigoDuplicado = "Ya existe un repuesto con este código.";
    private const string TipoEntrada = "ENTRADA";
    private const string TipoAjusteEntrada = "AJUSTE_ENTRADA";
    private const string TipoAjusteSalida = "AJUSTE_SALIDA";
    private readonly ApplicationDbContext _context;
    public RepuestosController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? busqueda, string? estado)
    {
        var repuestos = _context.Repuestos.AsNoTracking();
        var resumen = await repuestos.GroupBy(r => 1)
            .Select(g => new ResumenExistencias(
                g.Count(),
                g.Count(r => r.Stock > r.StockMinimo),
                g.Count(r => r.Stock > 0 && r.Stock <= r.StockMinimo),
                g.Count(r => r.Stock == 0)))
            .SingleOrDefaultAsync() ?? new ResumenExistencias(0, 0, 0, 0);

        var consulta = repuestos.Include(r => r.Proveedor).AsQueryable();
        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            busqueda = busqueda.Trim();
            consulta = consulta.Where(r => r.Codigo.Contains(busqueda) || r.Nombre.Contains(busqueda));
        }
        consulta = estado switch
        {
            "disponible" => consulta.Where(r => r.Stock > r.StockMinimo),
            "bajo" => consulta.Where(r => r.Stock > 0 && r.Stock <= r.StockMinimo),
            "agotado" => consulta.Where(r => r.Stock == 0),
            _ => consulta
        };

        var resultados = await consulta.OrderBy(r => r.Nombre).ThenBy(r => r.Codigo).ToListAsync();
        return View(new InventarioRepuestosViewModel(resultados, resumen, busqueda, estado));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var repuesto = await _context.Repuestos.Include(r => r.Proveedor).AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRepuesto == id);
        return repuesto == null ? NotFound() : View(repuesto);
    }

    public async Task<IActionResult> Create()
    {
        await CargarProveedoresAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Codigo,Nombre,Descripcion,Stock,StockMinimo,PrecioCompra,PrecioVenta,IdProveedor")] Repuesto repuesto)
    {
        Normalizar(repuesto);
        ValidarCamposObligatorios(repuesto);
        await CargarProveedoresParaGuardadoAsync(repuesto.IdProveedor);
        await ValidarCodigoAsync(repuesto.Codigo);
        if (ModelState.IsValid)
        {
            try
            {
                if (repuesto.Stock > 0)
                {
                    if (await ObtenerEmpleadoActivoAsync() is not int idEmpleado)
                        return RedirigirPorSesionInvalida();

                    repuesto.MovimientosInventario.Add(
                        NuevaEntrada(repuesto.Stock, "Stock inicial al registrar el repuesto.", idEmpleado));
                }

                // EF Core guarda el repuesto y su movimiento inicial en la misma transacción.
                _context.Add(repuesto);
                await _context.SaveChangesAsync();
                TempData["MensajeExito"] = "El repuesto se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException excepcion)
            {
                AgregarErrorDeGuardado(excepcion, "No se pudo registrar el repuesto. Intente nuevamente.");
            }
        }
        return View(repuesto);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var repuesto = await _context.Repuestos.FindAsync(id);
        if (repuesto == null) return NotFound();
        await CargarProveedoresAsync(repuesto.IdProveedor);
        return View(repuesto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdRepuesto,Codigo,Nombre,Descripcion,StockMinimo,PrecioCompra,PrecioVenta,IdProveedor")] Repuesto repuesto)
    {
        if (id != repuesto.IdRepuesto) return NotFound();
        var existente = await _context.Repuestos.FindAsync(id);
        if (existente == null) return NotFound();

        repuesto.Stock = existente.Stock;
        Normalizar(repuesto);
        ValidarCamposObligatorios(repuesto);
        await CargarProveedoresParaGuardadoAsync(repuesto.IdProveedor);
        await ValidarCodigoAsync(repuesto.Codigo, repuesto.IdRepuesto);
        if (ModelState.IsValid)
        {
            try
            {
                existente.Codigo = repuesto.Codigo;
                existente.Nombre = repuesto.Nombre;
                existente.Descripcion = repuesto.Descripcion;
                existente.StockMinimo = repuesto.StockMinimo;
                existente.PrecioCompra = repuesto.PrecioCompra;
                existente.PrecioVenta = repuesto.PrecioVenta;
                existente.IdProveedor = repuesto.IdProveedor;
                await _context.SaveChangesAsync();
                TempData["MensajeExito"] = "El repuesto se actualizó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Repuestos.AnyAsync(r => r.IdRepuesto == id)) return NotFound();
                ModelState.AddModelError(string.Empty, "No se pudo actualizar el repuesto. Intente nuevamente.");
            }
            catch (DbUpdateException excepcion)
            {
                AgregarErrorDeGuardado(excepcion, "No se pudo actualizar el repuesto. Intente nuevamente.");
            }
        }
        return View(repuesto);
    }

    [HttpGet]
    public async Task<IActionResult> Entrada(int? id)
    {
        if (await ObtenerEmpleadoActivoAsync() is null) return RedirigirPorSesionInvalida();

        return View(await CargarEntradaAsync(new EntradaInventarioViewModel { IdRepuesto = id }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrada(
        [Bind("IdRepuesto,Cantidad,Motivo")] EntradaInventarioViewModel entrada)
    {
        if (await ObtenerEmpleadoActivoAsync() is not int idEmpleado)
            return RedirigirPorSesionInvalida();

        await CargarEntradaAsync(entrada);
        if (entrada.IdRepuesto is > 0 && !entrada.Repuestos.Any(r => r.IdRepuesto == entrada.IdRepuesto))
            ModelState.AddModelError(nameof(entrada.IdRepuesto), "El repuesto seleccionado no existe.");

        if (!ModelState.IsValid) return View(entrada);

        var idRepuesto = entrada.IdRepuesto!.Value;
        var cantidad = entrada.Cantidad!.Value;
        try
        {
            await using var transaccion = await _context.Database.BeginTransactionAsync();

            // SQL suma sobre el stock vigente y comprueba el límite en la misma actualización.
            var actualizados = await _context.Repuestos
                .Where(r => r.IdRepuesto == idRepuesto && r.Stock <= int.MaxValue - cantidad)
                .ExecuteUpdateAsync(cambios => cambios.SetProperty(r => r.Stock, r => r.Stock + cantidad));

            if (actualizados == 1)
            {
                var movimiento = NuevaEntrada(cantidad, entrada.Motivo!.Trim(), idEmpleado);
                movimiento.IdRepuesto = idRepuesto;
                _context.MovimientosInventario.Add(movimiento);
                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["MensajeExito"] = "La entrada se registró y las existencias se actualizaron correctamente.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception excepcion) when (excepcion is DbUpdateException or SqlException)
        {
            ModelState.AddModelError(string.Empty, "No se pudo completar el registro de la entrada. Consulte el historial antes de reintentar.");
            return View(entrada);
        }

        await CargarEntradaAsync(entrada);
        if (entrada.Repuestos.Any(r => r.IdRepuesto == idRepuesto))
            ModelState.AddModelError(nameof(entrada.Cantidad), "La cantidad supera el límite de existencias.");
        else
            ModelState.AddModelError(nameof(entrada.IdRepuesto), "El repuesto seleccionado ya no está disponible.");

        return View(entrada);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Ajustar(int? id)
    {
        if (await ObtenerEmpleadoActivoAsync() is null) return RedirigirPorSesionInvalida();
        return View(await CargarAjusteAsync(new AjusteInventarioViewModel { IdRepuesto = id }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajustar(
        [Bind("IdRepuesto,CantidadFisica,Motivo,StockObservado,UltimoMovimientoObservado")] AjusteInventarioViewModel ajuste)
    {
        if (await ObtenerEmpleadoActivoAsync() is not int idEmpleado)
            return RedirigirPorSesionInvalida();

        var campoCantidad = nameof(ajuste.CantidadFisica);
        if (ajuste.CantidadFisica is null &&
            ModelState.TryGetValue(campoCantidad, out var valorCantidad) &&
            !string.IsNullOrWhiteSpace(valorCantidad.AttemptedValue))
        {
            valorCantidad.Errors.Clear();
            ModelState.AddModelError(campoCantidad, "Ingrese un número entero entre 0 y 2.147.483.647.");
        }

        await CargarAjusteAsync(ajuste);
        if (ajuste.IdRepuesto is > 0 && !ajuste.Repuestos.Any(r => r.IdRepuesto == ajuste.IdRepuesto))
            ModelState.AddModelError(nameof(ajuste.IdRepuesto), "El repuesto seleccionado no existe.");

        if (!ModelState.IsValid) return View(ajuste);
        if (ajuste.StockObservado is not >= 0 || ajuste.UltimoMovimientoObservado is not >= 0)
        {
            ModelState.AddModelError(string.Empty, "Revise las existencias mostradas antes de confirmar el ajuste.");
            return View(ajuste);
        }

        var id = ajuste.IdRepuesto!.Value;
        var cantidad = ajuste.CantidadFisica!.Value;
        try
        {
            await using var transaccion = await _context.Database.BeginTransactionAsync();

            // El bloqueo del repuesto mantiene estable el stock mientras se comprueba el historial.
            var repuesto = await _context.Repuestos
                .FromSqlInterpolated($"SELECT * FROM [dbo].[Repuestos] WITH (UPDLOCK, HOLDLOCK) WHERE [IdRepuesto] = {id}")
                .SingleOrDefaultAsync();

            if (repuesto is not null)
            {
                var ultimoMovimiento = await _context.MovimientosInventario.Where(m => m.IdRepuesto == id)
                    .MaxAsync(m => (int?)m.IdMovimiento) ?? 0;

                // El último movimiento detecta cambios aunque el stock haya regresado al mismo número.
                if (repuesto.Stock == ajuste.StockObservado && ultimoMovimiento == ajuste.UltimoMovimientoObservado)
                {
                    var diferencia = cantidad - repuesto.Stock;
                    if (diferencia == 0)
                    {
                        TempData["MensajeExito"] = "El conteo coincide con las existencias. No se registró ningún movimiento.";
                        return RedirectToAction(nameof(Index));
                    }

                    repuesto.Stock = cantidad;
                    _context.MovimientosInventario.Add(new MovimientoInventario
                    {
                        IdRepuesto = id,
                        IdEmpleado = idEmpleado,
                        Tipo = diferencia > 0 ? TipoAjusteEntrada : TipoAjusteSalida,
                        Cantidad = Math.Abs(diferencia),
                        Motivo = ajuste.Motivo!.Trim(),
                        Fecha = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                    await transaccion.CommitAsync();
                    TempData["MensajeExito"] = "El ajuste se registró y las existencias se actualizaron correctamente.";
                    return RedirectToAction(nameof(Index));
                }
            }
        }
        catch (Exception excepcion) when (excepcion is DbUpdateException or SqlException)
        {
            ModelState.AddModelError(string.Empty,
                "No se pudo completar el ajuste. Consulte el historial antes de reintentar.");
            return View(ajuste);
        }

        await CargarAjusteAsync(ajuste);
        ModelState.AddModelError(string.Empty,
            "Las existencias cambiaron o el repuesto ya no está disponible. Revise el conteo y confirme nuevamente.");
        return View(ajuste);
    }

    private async Task<AjusteInventarioViewModel> CargarAjusteAsync(AjusteInventarioViewModel ajuste)
    {
        ajuste.Repuestos = await _context.Repuestos.AsNoTracking()
            .OrderBy(r => r.Nombre).ThenBy(r => r.Codigo)
            .Select(r => new RepuestoParaAjuste(r.IdRepuesto, r.Codigo, r.Nombre, r.Proveedor!.Nombre, r.Stock,
                r.MovimientosInventario.Max(m => (int?)m.IdMovimiento) ?? 0))
            .ToListAsync();
        return ajuste;
    }

    [HttpGet]
    public async Task<IActionResult> Historial(
        [Bind("IdRepuesto,Desde,Hasta,Tipo")] HistorialInventarioViewModel historial)
    {
        if (await ObtenerEmpleadoActivoAsync() is null) return RedirigirPorSesionInvalida();

        historial.Repuestos = await _context.Repuestos.AsNoTracking()
            .OrderBy(r => r.Nombre).ThenBy(r => r.Codigo)
            .Select(r => new SelectListItem(r.Codigo + " — " + r.Nombre, r.IdRepuesto.ToString()))
            .ToListAsync();

        if (historial.Desde > historial.Hasta)
            ModelState.AddModelError(nameof(historial.Hasta), "La fecha final debe ser igual o posterior a la fecha inicial.");

        if (historial.Tipo is not null && historial.Tipo is not (TipoEntrada or "SALIDA" or TipoAjusteEntrada or TipoAjusteSalida))
            ModelState.AddModelError(nameof(historial.Tipo), "Seleccione un tipo de movimiento válido.");

        if (!ModelState.IsValid) return View(historial);

        var consulta = _context.MovimientosInventario.AsNoTracking();
        if (historial.Tipo is not null)
            consulta = consulta.Where(m => m.Tipo == historial.Tipo);
        if (historial.IdRepuesto is int idRepuesto)
            consulta = consulta.Where(m => m.IdRepuesto == idRepuesto);
        if (historial.Desde is DateOnly desde)
        {
            var inicio = desde.ToDateTime(TimeOnly.MinValue);
            consulta = consulta.Where(m => m.Fecha >= inicio);
        }
        if (historial.Hasta is DateOnly hasta && hasta < DateOnly.MaxValue)
        {
            var finExclusivo = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);
            consulta = consulta.Where(m => m.Fecha < finExclusivo);
        }

        historial.Movimientos = await consulta.OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.IdMovimiento)
            .Select(m => new MovimientoHistorial(
                m.Fecha, m.Repuesto!.Codigo, m.Repuesto.Nombre,
                m.Tipo, m.Cantidad, m.Motivo, m.Empleado!.Nombre + " " + m.Empleado.Apellido))
            .ToListAsync();

        return View(historial);
    }

    private async Task<EntradaInventarioViewModel> CargarEntradaAsync(EntradaInventarioViewModel entrada)
    {
        entrada.Repuestos = await _context.Repuestos.AsNoTracking()
            .OrderBy(r => r.Nombre).ThenBy(r => r.Codigo)
            .Select(r => new RepuestoParaEntrada(r.IdRepuesto, r.Codigo, r.Nombre, r.Proveedor!.Nombre, r.Stock))
            .ToListAsync();
        return entrada;
    }

    private async Task<int?> ObtenerEmpleadoActivoAsync()
    {
        var empleado = HttpContext.Session.GetInt32("IdEmpleado");
        var rol = HttpContext.Session.GetInt32("IdRol");
        if (empleado is not int idEmpleado || rol is not int idRol) return null;

        return await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado && e.IdRol == idRol && e.Estado)
            ? idEmpleado
            : null;
    }

    private IActionResult RedirigirPorSesionInvalida()
    {
        TempData["ErrorPermiso"] = "La sesión ya no corresponde a un empleado activo con ese rol. Cierre sesión e ingrese nuevamente.";
        return RedirectToAction("Index", "Home");
    }

    private static MovimientoInventario NuevaEntrada(int cantidad, string motivo, int idEmpleado) => new()
    {
        Tipo = TipoEntrada,
        Cantidad = cantidad,
        Fecha = DateTime.Now,
        Motivo = motivo,
        IdEmpleado = idEmpleado
    };

    private void AgregarErrorDeGuardado(DbUpdateException excepcion, string mensaje)
    {
        if (excepcion.InnerException is SqlException errorSql && errorSql.Errors.Cast<SqlError>().Any(error =>
            error.Number is 2601 or 2627 && error.Message.Contains("'IX_Repuestos_Codigo'", StringComparison.Ordinal)))
        {
            ModelState.AddModelError(nameof(Repuesto.Codigo), MensajeCodigoDuplicado);
            return;
        }

        ModelState.AddModelError(string.Empty, mensaje);
    }

    private async Task ValidarCodigoAsync(string codigo, int? idActual = null)
    {
        if (!string.IsNullOrWhiteSpace(codigo) && await _context.Repuestos
            .AnyAsync(r => r.Codigo == codigo && (!idActual.HasValue || r.IdRepuesto != idActual.Value)))
            ModelState.AddModelError(nameof(Repuesto.Codigo), MensajeCodigoDuplicado);
    }

    private async Task CargarProveedoresParaGuardadoAsync(int idProveedor)
    {
        var proveedores = await CargarProveedoresAsync(idProveedor);
        if (idProveedor > 0 && !proveedores.Any(p => p.IdProveedor == idProveedor))
            ModelState.AddModelError(nameof(Repuesto.IdProveedor), "El proveedor seleccionado no existe.");
    }

    private async Task<List<Proveedor>> CargarProveedoresAsync(int? seleccionado = null)
    {
        var proveedores = await _context.Proveedores.AsNoTracking().OrderBy(p => p.Nombre).ToListAsync();
        ViewBag.IdProveedor = new SelectList(proveedores,
            nameof(Proveedor.IdProveedor), nameof(Proveedor.Nombre), seleccionado);
        return proveedores;
    }

    private static void Normalizar(Repuesto repuesto)
    {
        repuesto.Codigo = repuesto.Codigo?.Trim() ?? string.Empty;
        repuesto.Nombre = repuesto.Nombre?.Trim() ?? string.Empty;
        repuesto.Descripcion = string.IsNullOrWhiteSpace(repuesto.Descripcion) ? null : repuesto.Descripcion.Trim();
    }

    private void ValidarCamposObligatorios(Repuesto repuesto)
    {
        if (string.IsNullOrWhiteSpace(repuesto.Codigo))
            ModelState.AddModelError(nameof(Repuesto.Codigo), "El código es obligatorio.");
        if (string.IsNullOrWhiteSpace(repuesto.Nombre))
            ModelState.AddModelError(nameof(Repuesto.Nombre), "El nombre es obligatorio.");
    }
}
