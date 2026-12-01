using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    public class RolModulo
    {
        [Key]
        public int IdRolModulo { get; set; }

        [Required]
        public int IdRol { get; set; }

        [ForeignKey("IdRol")]
        public Rol? Rol { get; set; }

        [Required]
        public int IdModulo { get; set; }

        [ForeignKey("IdModulo")]
        public Modulo? Modulo { get; set; }
    }
}