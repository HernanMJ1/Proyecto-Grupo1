using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models
{
    // ViewModel para el formulario de creación de una cotización.
    // La cotización es libre e independiente: no depende de órdenes ni facturas.
    public class CotizacionViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente.")]
        public int IdCliente { get; set; }

        // Opcional: una cotización puede especificar el equipo o no.
        public int? IdEquipo { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder 500 caracteres.")]
        public string? Observaciones { get; set; }

        // Líneas de la cotización serializadas en JSON desde el formulario.
        public string LineasJson { get; set; } = string.Empty;

        // Líneas en blanco para el primer render del formulario.
        public List<CotizacionItemViewModel> Lineas { get; set; } = new();
    }

    public class CotizacionItemViewModel
    {
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(255, ErrorMessage = "La descripción no puede exceder 255 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(1, 9999, ErrorMessage = "La cantidad debe ser al menos 1.")]
        public int Cantidad { get; set; } = 1;

        [Required]
        [Range(typeof(decimal), "0", "9999999999.99", ErrorMessage = "El precio unitario no puede ser negativo.")]
        public decimal PrecioUnitario { get; set; }

        public decimal Importe => Cantidad * PrecioUnitario;
    }

    // ViewModel para la consulta/verificación de una cotización por su código.
    public class ConsultaCotizacionViewModel
    {
        [Required(ErrorMessage = "Ingrese el código de la cotización.")]
        [StringLength(20)]
        [Display(Name = "Código de cotización")]
        public string NumeroCotizacion { get; set; } = string.Empty;
    }
}
