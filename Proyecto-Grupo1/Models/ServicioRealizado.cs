using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    public class ServicioRealizado
    {
        [Key]
        public int ServicioRealizadoId { get; set; }

        [Required]
        public int OrdenId { get; set; }

        public int? ServicioId { get; set; }

        [ForeignKey("ServicioId")]
        public virtual ServicioCatalogo? ServicioCatalogo { get; set; }

        [Required(ErrorMessage = "El nombre o descripción del servicio realizado es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Servicio Realizado")]
        public string NombreServicio { get; set; } = string.Empty;

        [StringLength(400)]
        [Display(Name = "Detalle Técnico Ejecutado")]
        public string? DetalleEjecucion { get; set; }

        [StringLength(120)]
        [Display(Name = "Técnico Responsable")]
        public string? TecnicoResponsable { get; set; }

        [Range(1, 500, ErrorMessage = "Ingrese una cantidad válida.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; } = 1;

        [Range(0.1, 720, ErrorMessage = "Ingrese las horas empleadas.")]
        [Column(TypeName = "decimal(6,2)")]
        [Display(Name = "Horas Empleadas")]
        public decimal HorasEmpleadas { get; set; } = 1;

        [Required]
        [Range(0, 999999, ErrorMessage = "Ingrese un costo unitario válido.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Costo Unitario")]
        public decimal CostoUnitario { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal")]
        public decimal Subtotal { get; set; }

        [Display(Name = "Fecha de Ejecución")]
        public DateTime FechaRealizacion { get; set; } = DateTime.Now;
    }
}
