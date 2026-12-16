using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    // Cotización persistida en base de datos: documento independiente que NO se
    // convierte en factura ni sigue el flujo SAR/CAI. Solo se almacena para
    // auditoría y para poder verificarla por su código (Consultar cotización).
    public class Cotizacion
    {
        [Key]
        public int IdCotizacion { get; set; }

        // Código único y legible, ej. COT-000001 (verificable por cualquier usuario).
        [Required]
        [StringLength(20)]
        public string NumeroCotizacion { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        // Opcional: la cotización puede especificar el equipo o no.
        public int? IdEquipo { get; set; }

        [ForeignKey(nameof(IdEquipo))]
        public Equipo? Equipo { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }

        // ISV 15%: Math.Round(Subtotal * 0.15m, 2) — recalculado en el servidor.
        [Column(TypeName = "decimal(12,2)")]
        public decimal Impuesto { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Total { get; set; }

        // Vigencia: 3 días desde la emisión (los precios pueden variar).
        public int VigenciaDias { get; set; } = 3;

        public DateTime FechaExpiracion { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        // Auditoría: empleado que generó la cotización (no es una clave foránea
        // para no impedir la baja de empleados históricos).
        [StringLength(100)]
        public string? UsuarioCreacion { get; set; }

        public ICollection<CotizacionDetalle> Detalles { get; set; } = new List<CotizacionDetalle>();
    }
}
