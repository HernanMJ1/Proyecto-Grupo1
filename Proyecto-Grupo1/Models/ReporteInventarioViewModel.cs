using Microsoft.AspNetCore.Mvc.Rendering;

namespace Proyecto_Grupo1.Models;

public class ReporteInventarioViewModel
{
    public int? IdProveedor { get; set; }
    public string? Busqueda { get; set; }
    public string? Estado { get; set; }
    public IReadOnlyList<SelectListItem> Proveedores { get; set; } = [];
    public IReadOnlyList<FilaReporteInventario> Filas { get; set; } = [];
    public long TotalUnidades => Filas.Sum(r => (long)r.Stock);
    public decimal TotalCompra => Filas.Sum(r => r.ValorCompra);
    public decimal TotalVenta => Filas.Sum(r => r.ValorVenta);
}

public record FilaReporteInventario(string Codigo, string Nombre, string Proveedor,
    int Stock, int StockMinimo, decimal PrecioCompra, decimal PrecioVenta)
{
    public string Disponibilidad => Stock == 0 ? "Agotado" : Stock <= StockMinimo ? "Stock bajo" : "Disponible";
    public decimal ValorCompra => Stock * PrecioCompra;
    public decimal ValorVenta => Stock * PrecioVenta;
}
