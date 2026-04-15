using System.ComponentModel.DataAnnotations;

namespace web.Models;

public class UsuarioRegistro
{
    [Required(ErrorMessage = "El nombre es requerido")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "Los apellidos son requeridos")]
    public string Apellidos { get; set; }

    [Required(ErrorMessage = "El correo es requerido")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    public string CorreoElectronico { get; set; }

    [Required(ErrorMessage = "La contraseña es requerida")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Debes confirmar la contraseña")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden")]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "El nombre de usuario es requerido")]
    public string NombreUsuario { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "Selecciona un tipo de usuario")]
    public int? UserTypeId { get; set; }

    [Required(ErrorMessage = "Selecciona un país")]
    public int? CountryId { get; set; }

    [Required(ErrorMessage = "Selecciona una ciudad")]
    public int? CityId { get; set; }

    [Required(ErrorMessage = "El número de teléfono es requerido")]
    public string Telefono { get; set; }

    [Required(ErrorMessage = "Selecciona una ocupación")]
    public int? OccupationId { get; set; }

    public List<int> InterestIds { get; set; } = new();

    [Required(ErrorMessage = "Selecciona una opción")]
    public string ComoTeEnteraste { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar los términos")]
    public bool AceptaTerminos { get; set; }
}
