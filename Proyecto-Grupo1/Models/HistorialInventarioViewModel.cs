using Microsoft.AspNetCore.Mvc.Rendering;

namespace Proyecto_Grupo1.Models;

public class HistorialInventarioViewModel
{
    public int? IdRepuesto { get; set; }
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public string? Tipo { get; set; }
    public IReadOnlyList<SelectListItem> Repuestos { get; set; } = [];
    public IReadOnlyList<MovimientoHistorial> Movimientos { get; set; } = [];
}

public record MovimientoHistorial(
    DateTime Fecha, string Codigo, string Nombre, string Tipo, int Cantidad, string? Motivo, string Empleado)
{
    public string TipoMostrado => Tipo switch
    {
        "AJUSTE_ENTRADA" => "Ajuste (aumento)",
        "AJUSTE_SALIDA" => "Ajuste (disminución)",
        _ => Tipo
    };
}
