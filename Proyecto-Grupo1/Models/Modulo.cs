using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    public class Modulo
    {
        [Key]
        public int IdModulo { get; set; }

        [Required(ErrorMessage = "El nombre del módulo es obligatorio.")]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El controlador es obligatorio.")]
        [StringLength(80)]
        public string Controlador { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Accion { get; set; } = "Index";

        [StringLength(60)]
        public string? Icono { get; set; }

        public int Orden { get; set; } = 1;
        public bool Estado { get; set; } = true;

        [Required]
        [Display(Name = "Grupo")]
        public int IdModuloAgrupado { get; set; }

        [ForeignKey("IdModuloAgrupado")]
        public ModuloAgrupado? ModuloAgrupado { get; set; }

        public ICollection<RolModulo> RolModulos { get; set; } = new List<RolModulo>();
    }
}