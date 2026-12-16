using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models;

public class AjusteInventarioViewModel
{
    [Display(Name = "Repuesto")]
    [Required(ErrorMessage = "Seleccione un repuesto.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un repuesto válido.")]
    public int? IdRepuesto { get; set; }

    [Display(Name = "Cantidad física")]
    [Required(ErrorMessage = "Indique la cantidad física.")]
    [Range(0, int.MaxValue, ErrorMessage = "La cantidad física debe estar entre 0 y 2.147.483.647.")]
    public int? CantidadFisica { get; set; }

    [Required(ErrorMessage = "Indique el motivo del ajuste.")]
    [StringLength(250, ErrorMessage = "El motivo no puede exceder 250 caracteres.")]
    public string? Motivo { get; set; }

    public int? StockObservado { get; set; }
    public int? UltimoMovimientoObservado { get; set; }
    public IReadOnlyList<RepuestoParaAjuste> Repuestos { get; set; } = [];
}

public record RepuestoParaAjuste(
    int IdRepuesto, string Codigo, string Nombre, string Proveedor, int Stock, int UltimoMovimiento);
