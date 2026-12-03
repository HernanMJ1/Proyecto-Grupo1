namespace Proyecto_Grupo1.Models;

public record ResumenExistencias(int Total, int Disponibles, int StockBajo, int Agotados);

public record InventarioRepuestosViewModel(
    IReadOnlyList<Repuesto> Repuestos, ResumenExistencias Resumen, string? Busqueda, string? Estado);
