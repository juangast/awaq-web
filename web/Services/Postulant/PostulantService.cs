using System.Text.Json;
using web.Models;

namespace web.Services;

public class PostulantService : IPostulantService
{
    private readonly HttpClient _httpClient;

    public PostulantService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PostulantResponseViewModel?> GetPostulantById(int postulantId)
    {
        var response = await _httpClient.GetAsync($"postulante/{postulantId}");
        
        if (!response.IsSuccessStatusCode) 
            return null;

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var postulant = JsonSerializer.Deserialize<PostulantResponseViewModel>(json, options);

        return postulant;
    }

    public async Task<bool> UpdatePostulantProfile(int postulantId, PostulantViewModel model)
    {
        // Separar el nombre completo inteligentemente
        var nombres = model.NombreCompleto.Split(' ', 2);
        var firstName = nombres[0];
        var lastName = nombres.Length > 1 ? nombres[1] : "";

        var payload = new 
        { 
            first_name = firstName,
            last_name = lastName,
            email = model.CorreoElectronico,
            phone_number = model.Telefono,
            birth_date = model.FechaNacimiento?.ToString("yyyy-MM-dd"),
            city_id = model.CityId 
        };

        var response = await _httpClient.PutAsJsonAsync($"postulante/{postulantId}", payload);
        
        return response.IsSuccessStatusCode;
    }

    public async Task<List<PaisResponseViewModel>> GetAllCountries()
    {
        var response = await _httpClient.GetAsync("paises");
        
        response.EnsureSuccessStatusCode(); 

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var countries = JsonSerializer.Deserialize<List<PaisResponseViewModel>>(json, options) ?? new List<PaisResponseViewModel>();

        return countries;
    }

    public async Task<List<CiudadResponseViewModel>> GetCitiesByCountry(int countryId)
    {
        var response = await _httpClient.GetAsync($"ciudades/{countryId}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var cities = JsonSerializer.Deserialize<List<CiudadResponseViewModel>>(json, options) ?? new List<CiudadResponseViewModel>();

        return cities;
    }
}
