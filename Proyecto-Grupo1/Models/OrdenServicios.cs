using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Grupo1.Models
{
    [Table("OrdenesServicio")]
    public class OrdenServicios
    {
        [Key]
        public int Id { get { return IdOrdenServicio; } set { IdOrdenServicio = value; } }

        [Key]
        public int IdOrdenServicio { get; set; }    

        [Required]
        [StringLength(50)]
        public string NumeroOrden { get; set; } = string.Empty;

        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public virtual Cliente? Cliente { get; set; }

        public int EquipoId { get; set; }
        [ForeignKey("EquipoId")]
        public virtual Equipo? Equipo { get; set; }

        public int EmpleadoId { get; set; }
        [ForeignKey("EmpleadoId")]
        public virtual Empleado? Empleado { get; set; }

        [Required]
        public string ProblemaReportado { get; set; } = string.Empty;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Required]
        public DateTime FechaEstimadaEntrega { get; set; }

        public DateTime? FechaEntregaReal { get; set; }

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

    }
}
