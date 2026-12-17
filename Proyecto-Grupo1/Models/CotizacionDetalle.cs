using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    // Línea de una cotización. Es un "snapshot": guarda la descripción y el precio
    // al momento de cotizar, sin depender de catálogos posteriores (repuestos pueden
    // cambiar o eliminarse sin afectar la cotización ya emitida).
    public class CotizacionDetalle
    {
        [Key]
        public int IdCotizacionDetalle { get; set; }

        public int IdCotizacion { get; set; }

        [ForeignKey(nameof(IdCotizacion))]
        public Cotizacion? Cotizacion { get; set; }

        // Puede venir del desplegable de Repuestos o ser texto libre del técnico.
        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; } = string.Empty;

        [Range(1, 9999)]
        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Importe { get; set; }
    }
}
