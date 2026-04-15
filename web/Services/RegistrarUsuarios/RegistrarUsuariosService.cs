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
            birth_date = model.FechaNacimiento.ToString("yyyy-MM-dd"),
            city_id = model.CityId,
            user_type_id = model.UserTypeId,
            occupation_id = model.OccupationId,
            awaq_interest_reason = model.ComoTeEnteraste,
            interest_ids = model.InterestIds
        };

        var response = await _httpClient.PostAsJsonAsync("postulantes", payload);
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        if (!response.IsSuccessStatusCode)
        {
            var message = doc.RootElement.TryGetProperty("error", out var err)
                ? err.GetString()
                : $"Error registrando postulante ({(int)response.StatusCode})";
            throw new Exception(message);
        }

        return doc.RootElement.GetProperty("postulant_id").GetInt32();
    }
}
