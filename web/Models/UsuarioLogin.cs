using System.ComponentModel.DataAnnotations;

namespace web.Models;

public class UsuarioLogin
{
    [Required(ErrorMessage = "El usuario es requerido")]
    public string Username {get; set;}

    [Required(ErrorMessage = "La contraseña es requerida")]
    public string Password {get; set;}
}