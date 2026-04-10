using web.Models;

namespace web.Services;

public interface ITiendaService
{
    Task<List<SkinViewModel>> GetSkinsByPostulant(int postulantId);
}
