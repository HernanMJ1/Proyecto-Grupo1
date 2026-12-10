using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    public class ServicioCatalogo
    {
        [Key]
        public int ServicioId { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(25)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
        [StringLength(120)]
        [Display(Name = "Nombre del Servicio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [StringLength(60)]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; } = "Mantenimiento";

        [StringLength(400)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio base es obligatorio.")]
        [Range(0, 999999, ErrorMessage = "Ingrese un precio válido.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Precio Base")]
        public decimal PrecioBase { get; set; }

        [Range(1, 720, ErrorMessage = "Ingrese entre 1 y 720 horas.")]
        [Display(Name = "Tiempo Estimado (Horas)")]
        public int TiempoEstimadoHoras { get; set; } = 2;

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }
    }
}
