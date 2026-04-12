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

        return skins;
    }

    public async Task<CoinsViewModel> GetCoinsByPostulant(int postulantId)
    {
        var response = await _httpClient.GetAsync($"coins/{postulantId}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var coins = JsonSerializer.Deserialize<CoinsViewModel>(json, options) ?? new CoinsViewModel();

        return coins;
    }

    public async Task<CoinsViewModel> BuySkin(int postulantId, int skinId)
    {
        var payload = new { postulant_id = postulantId, skin_id = skinId };
        var response = await _httpClient.PostAsJsonAsync("skins/buy", payload);
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        if (!response.IsSuccessStatusCode)
            throw new Exception(doc.RootElement.GetProperty("error").GetString());

        var remaining = doc.RootElement.GetProperty("remaining_coins").GetInt32();
        return new CoinsViewModel { coins = remaining };
    }

    public async Task<int> EquipSkin(int postulantId, int skinId)
    {
        var payload = new { postulant_id = postulantId, skin_id = skinId };
        var response = await _httpClient.PutAsJsonAsync("skins/equip", payload);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("selected_skin_id").GetInt32();
    }
}
