using System.Text.Json.Serialization;

namespace web.Models;

public class LoginResponse
{   
    [JsonPropertyName("IdUsuario")]
    public int IdUsuario {get; set;}
    
    [JsonPropertyName("TipoUsuario")]
    public string TipoUsuario {get; set;}
}