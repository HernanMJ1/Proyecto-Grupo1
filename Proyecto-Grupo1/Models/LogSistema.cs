using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    [Table("LogSistema")]
    public class LogSistema
    {
        [Key]
        public int IdLog { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(120)]
        public string Usuario { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Rol { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Modulo { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Accion { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Detalle { get; set; } = string.Empty;

        [StringLength(45)]
        public string? IpOrigen { get; set; }
    }
}