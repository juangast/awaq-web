using web.Models;

namespace web.Services;

public interface IRegistrarUsuariosService
{
    Task<List<PaisResponseViewModel>> GetPaises();
    Task<List<CiudadResponseViewModel>> GetCiudadesByPais(int countryId);
    Task<List<TipoUsuarioResponseViewModel>> GetTiposUsuario();
    Task<List<OcupacionResponseViewModel>> GetOcupaciones();
    Task<List<InteresResponseViewModel>> GetIntereses();
    Task<int> RegisterPostulant(UsuarioRegistro model);
}
