using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
        [StringLength(60)]
        [Display(Name = "Rol")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        public bool Estado { get; set; } = true;

        public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
        public ICollection<RolModulo> RolModulos { get; set; } = new List<RolModulo>();
    }
}