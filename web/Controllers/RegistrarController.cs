using Microsoft.AspNetCore.Mvc;
using web.Models;
using web.Services;

namespace web.Controllers;

public class RegistrarController : Controller
{
    private readonly IRegistrarUsuariosService _registrarUsuariosService;

    public RegistrarController(IRegistrarUsuariosService registrarUsuariosService)
    {
        _registrarUsuariosService = registrarUsuariosService;
    }

    public async Task<IActionResult> Registrar()
    {
        var paisesTask = _registrarUsuariosService.GetPaises();
        var tiposUsuarioTask = _registrarUsuariosService.GetTiposUsuario();
        var ocupacionesTask = _registrarUsuariosService.GetOcupaciones();
        var interesesTask = _registrarUsuariosService.GetIntereses();

        await Task.WhenAll(paisesTask, tiposUsuarioTask, ocupacionesTask, interesesTask);

        ViewBag.Countries = paisesTask.Result;
        ViewBag.UserTypes = tiposUsuarioTask.Result;
        ViewBag.Occupations = ocupacionesTask.Result;
        ViewBag.Interests = interesesTask.Result;

        return View(new UsuarioRegistro());
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(int countryId)
    {
        var cities = await _registrarUsuariosService.GetCiudadesByPais(countryId);
        return Json(cities);
    }
}
