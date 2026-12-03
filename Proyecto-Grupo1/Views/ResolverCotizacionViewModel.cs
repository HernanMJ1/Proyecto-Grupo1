using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Proyecto_Grupo1.Models;

namespace Proyecto_Grupo1.ViewModels
{
    public class ResolverCotizacionViewModel
    {
        public int CotizacionId { get; set; }
        public int OrdenId { get; set; }
        public string NumeroCotizacion { get; set; } = string.Empty;
        public DateTime FechaEmision { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal TotalCotizacion { get; set; }
        public string EstadoActual { get; set; } = string.Empty;
        public List<CotizacionDetalle> Detalles { get; set; } = new List<CotizacionDetalle>();

        [Required(ErrorMessage = "Debe seleccionar si la cotización fue Aprobada o Rechazada.")]
        [Display(Name = "Decisión del Cliente")]
        public string DecisionEstado { get; set; } = "Aprobada"; // "Aprobada" o "Rechazada"

        [Required(ErrorMessage = "Indique el nombre del cliente o contacto que responde.")]
        [StringLength(120)]
        [Display(Name = "Respondido por")]
        public string RespondidoPor { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Motivo / Observaciones")]
        public string? MotivoRespuesta { get; set; }
    }
}
