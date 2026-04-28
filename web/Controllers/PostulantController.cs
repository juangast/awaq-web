using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using web.Models;
using web.Services;

namespace web.Controllers;

public class PostulantController : Controller
{
    private readonly IPostulantService _postulantService;

    public PostulantController(IPostulantService postulantService)
    {
        _postulantService = postulantService;
    }

    public async Task<IActionResult> Postulant()
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;

        var datos = await _postulantService.GetPostulantById(postulantId);
        var paises = await _postulantService.GetAllCountries();

        var model = new PostulantViewModel();

        if (datos != null)
        {
            model.NombreCompleto = $"{datos.first_name} {datos.last_name}";
            model.CorreoElectronico = datos.email;
            model.Telefono = datos.phone_number;
            model.CountryId = datos.country_id;
            model.CityId = datos.city_id;

            if (DateTime.TryParse(datos.birth_date, out var fecha))
            {
                model.FechaNacimiento = fecha;
            }
        }

        model.PaisesDisponibles = paises;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Postulant(PostulantViewModel model)
    {
        var paises = await _postulantService.GetAllCountries();
        
        if (ModelState.IsValid)
        {
            var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;

            if (model.CityId.HasValue)
            {
                var exito = await _postulantService.UpdatePostulantProfile(postulantId, model);
                
                if (exito)
                {
                    TempData["Confirmacion"] = "Tu postulación ha sido enviada con éxito. Pronto nos pondremos en contacto contigo.";
                    return RedirectToAction("Postulant");
                }
                
                ModelState.AddModelError(string.Empty, "Hubo un error de conexión al actualizar la ciudad.");
            }
        }

        model.PaisesDisponibles = paises; 
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetCiudades(int countryId)
    {
        var ciudades = await _postulantService.GetCitiesByCountry(countryId);
        return Json(ciudades);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
