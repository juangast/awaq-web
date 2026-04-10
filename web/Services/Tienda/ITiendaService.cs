using web.Models;

namespace web.Services;

public interface ITiendaService
{
    Task<List<SkinViewModel>> GetSkinsByPostulant(int postulantId);
    Task<CoinsViewModel> GetCoinsByPostulant(int postulantId);
    Task<CoinsViewModel> BuySkin(int postulantId, int skinId);
    Task<int> EquipSkin(int postulantId, int skinId);
}
