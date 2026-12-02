using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models;

public class EntradaInventarioViewModel
{
    [Display(Name = "Repuesto")]
    [Required(ErrorMessage = "Seleccione un repuesto.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un repuesto válido.")]
    public int? IdRepuesto { get; set; }

    [Display(Name = "Cantidad recibida")]
    [Required(ErrorMessage = "Indique la cantidad recibida.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero y no exceder 2.147.483.647.")]
    public int? Cantidad { get; set; }

    [Required(ErrorMessage = "Indique el motivo de la entrada.")]
    [StringLength(250, ErrorMessage = "El motivo no puede exceder 250 caracteres.")]
    public string? Motivo { get; set; }

    public IReadOnlyList<RepuestoParaEntrada> Repuestos { get; set; } = [];
}

public record RepuestoParaEntrada(int IdRepuesto, string Codigo, string Nombre, string Proveedor, int Stock);
