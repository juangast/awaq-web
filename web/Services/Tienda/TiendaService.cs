using System.Text.Json;
using web.Models;

namespace web.Services;

public class TiendaService : ITiendaService
{
    private readonly HttpClient _httpClient;

    public TiendaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SkinViewModel>> GetSkinsByPostulant(int postulantId)
    {
        var response = await _httpClient.GetAsync($"skins/{postulantId}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var skins = JsonSerializer.Deserialize<List<SkinViewModel>>(json, options) ?? new List<SkinViewModel>();

        // Strip the /img/tienda/ prefix from image_url, keep just the filename
        foreach (var skin in skins)
        {
            if (!string.IsNullOrEmpty(skin.ImageUrl))
            {
                skin.ImageUrl = Path.GetFileName(skin.ImageUrl);
            }
        }

        return skins;
    }
}
