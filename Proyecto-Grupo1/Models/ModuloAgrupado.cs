using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models
{
    public class ModuloAgrupado
    {
        [Key]
        public int IdModuloAgrupado { get; set; }

        [Required(ErrorMessage = "El nombre del grupo es obligatorio.")]
        [StringLength(80)]
        [Display(Name = "Módulo Agrupado")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Icono { get; set; }

        public int Orden { get; set; } = 1;
        public bool Estado { get; set; } = true;

        public ICollection<Modulo> Modulos { get; set; } = new List<Modulo>();
    }
}