using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.ViewModels
{
    public class CrearCotizacionViewModel
    {
        public int OrdenId { get; set; }
        public int? DiagnosticoId { get; set; }
        public string? DiagnosticoResumen { get; set; }

        [Display(Name = "Días de Vigencia")]
        [Range(1, 365, ErrorMessage = "Ingrese entre 1 y 365 días.")]
        public int DiasVigencia { get; set; } = 15;

        [Required]
        [Display(Name = "Estado de Cotización")]
        public string Estado { get; set; } = "Enviada";

        [Required]
        [Range(0, 999999, ErrorMessage = "Monto inválido.")]
        [Display(Name = "Mano de Obra")]
        public decimal ManoObra { get; set; }

        [Range(0, 999999, ErrorMessage = "Descuento inválido.")]
        [Display(Name = "Descuento")]
        public decimal Descuento { get; set; }

        [Display(Name = "Condiciones / Garantía")]
        public string? CondicionesGarantia { get; set; } = "Garantía de 30 días sobre mano de obra y repuestos instalados. Precios sujetos a disponibilidad de stock.";

        public List<CotizacionItemInput> Items { get; set; } = new List<CotizacionItemInput>();
    }

    public class CotizacionItemInput
    {
        public string Concepto { get; set; } = string.Empty;
        public int Cantidad { get; set; } = 1;
        public decimal PrecioUnitario { get; set; }
    }
}
