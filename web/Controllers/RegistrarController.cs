using Microsoft.AspNetCore.Mvc;
using web.Models;
using web.Services;

namespace web.Controllers;

public class RegistrarController : Controller
{
    private readonly IPostulantService _postulantService;

    public RegistrarController(IPostulantService postulantService)
    {
        _postulantService = postulantService;
    }

    public async Task<IActionResult> Registrar()
    {
        ViewBag.Countries = await _postulantService.GetAllCountries();
        return View(new UsuarioRegistro());
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(int countryId)
    {
        var cities = await _postulantService.GetCitiesByCountry(countryId);
        return Json(cities);
    }
}
