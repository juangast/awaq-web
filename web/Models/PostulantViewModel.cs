using System.ComponentModel.DataAnnotations;

namespace web.Models
{
    public class PostulantViewModel
    {
        [Required(ErrorMessage = "El/los nombre(s) es obligatorio")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El/los apellido(s) es obligatorio")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un formato de correo válido")]
        public string CorreoElectronico { get; set; }

        [Required(ErrorMessage = "Seleccionar el país es obligatorio")]
        public string Pais { get; set; }

        [Required(ErrorMessage = "Seleccionar la ciudad es obligatoria")]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "Se requiere el día")]
        public int? DiaNacimiento { get; set; }

        [Required(ErrorMessage = "Se requiere el mes")]
        public int? MesNacimiento { get; set; }

        [Required(ErrorMessage = "Se requiere el año")]
        public int? AnoNacimiento { get; set; }

        [Required(ErrorMessage = "El código es requerido")]
        public string CodigoTelefono { get; set; }

        [Required(ErrorMessage = "El número telefónico es obligatorio")]
        public string NumeroTelefono { get; set; }
    }
}
