using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    public class Cotizacion
    {
        [Key]
        public int CotizacionId { get; set; }

        [Required]
        public int OrdenId { get; set; }

        public int? DiagnosticoId { get; set; }

        [Required]
        [StringLength(30)]
        public string NumeroCotizacion { get; set; } = string.Empty; // Ej: COT-2026-0001

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public DateTime FechaVencimiento { get; set; } = DateTime.Now.AddDays(15);

        // Estados: "Borrador", "Enviada", "Aprobada", "Rechazada", "Vencida"
        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Enviada";

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Mano de Obra")]
        public decimal ManoObra { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal Repuestos")]
        public decimal SubtotalRepuestos { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Descuento")]
        public decimal Descuento { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total a Cotizar")]
        public decimal TotalCotizacion { get; set; }

        [StringLength(500)]
        [Display(Name = "Condiciones / Garantía")]
        public string? CondicionesGarantia { get; set; }

        public virtual ICollection<CotizacionDetalle> Detalles { get; set; } = new List<CotizacionDetalle>();

        [Display(Name = "Fecha de Decisión")]
        public DateTime? FechaDecision { get; set; }

        [StringLength(120)]
        [Display(Name = "Aprobado / Rechazado por")]
        public string? RespondidoPor { get; set; }

        [StringLength(500)]
        [Display(Name = "Motivo / Observaciones del Cliente")]
        public string? MotivoRespuesta { get; set; }
    }

    public class CotizacionDetalle
    {
        [Key]
        public int CotizacionDetalleId { get; set; }

        public int CotizacionId { get; set; }

        [ForeignKey("CotizacionId")]
        public virtual Cotizacion? Cotizacion { get; set; }

        [Required]
        [StringLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [Required]
        public int Cantidad { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }

        [NotMapped]
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
