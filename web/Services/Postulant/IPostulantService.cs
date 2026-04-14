using web.Models;

namespace web.Services;

public interface IPostulantService
{
    Task<PostulantResponseViewModel?> GetPostulantById(int postulantId);
    Task<bool> UpdatePostulantProfile(int postulantId, PostulantViewModel model);
    Task<List<PaisResponseViewModel>> GetAllCountries();
    Task<List<CiudadResponseViewModel>> GetCitiesByCountry(int countryId);
}
