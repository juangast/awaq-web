using System.Text.Json;
using web.Models;

namespace web.Services;
 
public class RegistrarUsuariosService : IRegistrarUsuariosService
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public RegistrarUsuariosService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<PaisResponseViewModel>> GetPaises()
    {
        var response = await _httpClient.GetAsync("paises");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var paises = JsonSerializer.Deserialize<List<PaisResponseViewModel>>(json, _jsonOptions);
        return paises ?? new List<PaisResponseViewModel>();
    }

    public async Task<List<CiudadResponseViewModel>> GetCiudadesByPais(int countryId)
    {
        var response = await _httpClient.GetAsync($"ciudades/{countryId}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var ciudades = JsonSerializer.Deserialize<List<CiudadResponseViewModel>>(json, _jsonOptions);
        return ciudades ?? new List<CiudadResponseViewModel>();
    }

    public async Task<List<TipoUsuarioResponseViewModel>> GetTiposUsuario()
    {
        var response = await _httpClient.GetAsync("tipos-usuario");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var tipos = JsonSerializer.Deserialize<List<TipoUsuarioResponseViewModel>>(json, _jsonOptions);
        return tipos ?? new List<TipoUsuarioResponseViewModel>();
    }

    public async Task<List<OcupacionResponseViewModel>> GetOcupaciones()
    {
        var response = await _httpClient.GetAsync("ocupaciones");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var ocupaciones = JsonSerializer.Deserialize<List<OcupacionResponseViewModel>>(json, _jsonOptions);
        return ocupaciones ?? new List<OcupacionResponseViewModel>();
    }

    public async Task<List<InteresResponseViewModel>> GetIntereses()
    {
        var response = await _httpClient.GetAsync("intereses");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var intereses = JsonSerializer.Deserialize<List<InteresResponseViewModel>>(json, _jsonOptions);
        return intereses ?? new List<InteresResponseViewModel>();
    }

    private static string TraducirError(string raw, int statusCode)
    {
        var lower = raw.ToLowerInvariant();

        if (lower.Contains("duplicate entry"))
        {
            if (lower.Contains("username")) return "El nombre de usuario ya está en uso, elige otro.";
            if (lower.Contains("email"))    return "El correo electrónico ya está registrado.";
            return "Ya existe un registro con esos datos.";
        }

        if (lower.Contains("cannot be null") || lower.Contains("doesn't have a default"))
            return "Faltan datos obligatorios. Revisa el formulario.";

        if (!string.IsNullOrEmpty(raw) && !raw.All(c => char.IsDigit(c) || c == ' ' || c == '(' || c == ')' || c == ':'))
            return raw;

        return $"Error al registrar la cuenta (código {statusCode}). Intenta de nuevo.";
    }

    public async Task<int> RegisterPostulant(UsuarioRegistro model)
    {
        var payload = new
        {
            username = model.NombreUsuario,
            first_name = model.Nombre,
            last_name = model.Apellidos,
            email = model.CorreoElectronico,
            password = model.Password,
            phone_number = model.Telefono,
            birth_date = model.FechaNacimiento!.Value.ToString("yyyy-MM-dd"),
            city_id = model.CityId!.Value,
            user_type_id = model.UserTypeId!.Value,
            occupation_id = model.OccupationId!.Value,
            awaq_interest_reason = model.ComoTeEnteraste,
            interest_ids = model.InterestIds
        };

        var response = await _httpClient.PostAsJsonAsync("postulantes", payload);
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        if (!response.IsSuccessStatusCode)
        {
            var raw = doc.RootElement.TryGetProperty("error", out var err)
                ? err.GetString() ?? ""
                : "";
            throw new Exception(TraducirError(raw, (int)response.StatusCode));
        }

        return doc.RootElement.GetProperty("postulant_id").GetInt32();
    }
}
