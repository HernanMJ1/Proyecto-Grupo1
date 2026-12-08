using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models
{
    public class ConfiguracionSarViewModel
    {
        [Required(ErrorMessage = "El nombre comercial es obligatorio.")]
        [Display(Name = "Nombre comercial del taller")]
        public string NombreEmpresa { get; set; } = "SMS-TALLER";

        [Required(ErrorMessage = "El RTN es obligatorio.")]
        [Display(Name = "RTN de la empresa")]
        public string RTNEmpresa { get; set; } = "0801-1999-12345";

        [Required(ErrorMessage = "El CAI es obligatorio.")]
        [Display(Name = "CAI Autorizado")]
        public string CAI { get; set; } = "38A9B2-44F10C-89E21D-65B401-7C39A0-1F";

        [Required(ErrorMessage = "El prefijo SAR es obligatorio.")]
        [Display(Name = "Prefijo de facturación (Establecimiento-Punto-Tipo)")]
        public string PrefijoSAR { get; set; } = "000-001-01-";

        [Required(ErrorMessage = "La fecha límite de emisión es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha límite de emisión")]
        public DateTime FechaLimiteEmision { get; set; } = new DateTime(2026, 12, 31);

        [Range(1, 99999999, ErrorMessage = "Ingrese un rango válido.")]
        [Display(Name = "Rango autorizado inicial")]
        public int RangoInicial { get; set; } = 1;

        [Range(1, 99999999, ErrorMessage = "Ingrese un rango válido.")]
        [Display(Name = "Rango autorizado final")]
        public int RangoFinal { get; set; } = 500;
    }
}