using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo1.Models
{
    public class Cliente
    {
        // Los setters recortan espacios antes de que se ejecute la validación,
        // para que un valor pegado con espacios extra no falle el regex.
        private string _nombre = string.Empty;
        private string _identidad = string.Empty;
        private string _telefono = string.Empty;
        private string? _correo;
        private string? _direccion;

        [Key]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ.' -]+$",
            ErrorMessage = "El nombre solo puede contener letras, espacios, guiones, puntos y apóstrofes.")]
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value?.Trim() ?? string.Empty;
        }

        // DNI hondureño: exactamente 13 dígitos, con guiones/espacios opcionales
        // como separadores de grupo (0801-1994-04821 o 0801199404821).
        [Required(ErrorMessage = "La identidad es obligatoria.")]
        [StringLength(30)]
        [RegularExpression(@"^\d{4}[-\s]?\d{4}[-\s]?\d{5}$",
            ErrorMessage = "La identidad debe tener exactamente 13 dígitos (formato 0801-1994-04821).")]
        [Display(Name = "Identidad")]
        public string Identidad
        {
            get => _identidad;
            set => _identidad = value?.Trim() ?? string.Empty;
        }

        // Teléfono/celular hondureño: 8 dígitos, guion opcional (9842-1130 o 98421130).
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(30)]
        [RegularExpression(@"^\d{4}[-\s]?\d{4}$",
            ErrorMessage = "El teléfono debe tener 8 dígitos (ejemplo: 9842-1130 o 98421130).")]
        [Display(Name = "Teléfono")]
        public string Telefono
        {
            get => _telefono;
            set => _telefono = value?.Trim() ?? string.Empty;
        }

        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(160, ErrorMessage = "El correo no puede superar los 160 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string? Correo
        {
            get => _correo;
            set => _correo = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        [StringLength(250, ErrorMessage = "La dirección no puede superar los 250 caracteres.")]
        [Display(Name = "Dirección")]
        public string? Direccion
        {
            get => _direccion;
            set => _direccion = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public bool Estado { get; set; } = true;

        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
        public ICollection<OrdenServicio> OrdenesServicio { get; set; } = new List<OrdenServicio>();
    }
}
