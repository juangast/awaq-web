using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace web.Models
{
    public class PostulantViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un formato de correo válido")]
        public string CorreoElectronico { get; set; }

        [Required(ErrorMessage = "Seleccionar el país es obligatorio")]
        public int? CountryId { get; set; }

        [Required(ErrorMessage = "Seleccionar la ciudad es obligatoria")]
        public int? CityId { get; set; }

        [Required(ErrorMessage = "Se requiere la fecha de nacimiento")]
        [DataType(DataType.Date)]
        public DateTime? FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El número telefónico es obligatorio")]
        [Phone(ErrorMessage = "Ingresa un formato de teléfono válido")]
        public string Telefono { get; set; }

        public IEnumerable<PaisResponseViewModel>? PaisesDisponibles { get; set; }
    }
}
