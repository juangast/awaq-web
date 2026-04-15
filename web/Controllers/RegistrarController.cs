using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using web.Models;
using web.Services;

namespace web.Controllers;

public class RegistrarController : Controller
{
    private static readonly TextInfo SpanishTextInfo = CultureInfo.GetCultureInfo("es-MX").TextInfo;

    private readonly IRegistrarUsuariosService _registrarUsuariosService;

    public RegistrarController(IRegistrarUsuariosService registrarUsuariosService)
    {
        _registrarUsuariosService = registrarUsuariosService;
    }

    public async Task<IActionResult> Registrar()
    {
        var vm = new RegistrarViewModel { Form = new UsuarioRegistro() };
        await PopulateLookups(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(RegistrarViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLookups(vm);
            return View(vm);
        }

        try
        {
            var newId = await _registrarUsuariosService.RegisterPostulant(vm.Form);
            TempData["RegistrarSuccess"] = $"Cuenta creada exitosamente (ID {newId}).";
            return RedirectToAction(nameof(Registrar));
        }
        catch (Exception ex)
        {
            TempData["RegistrarError"] = ex.Message;
            await PopulateLookups(vm);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(int countryId)
    {
        var cities = await _registrarUsuariosService.GetCiudadesByPais(countryId);
        return Json(cities);
    }

    private async Task PopulateLookups(RegistrarViewModel vm)
    {
        var paisesTask = _registrarUsuariosService.GetPaises();
        var tiposUsuarioTask = _registrarUsuariosService.GetTiposUsuario();
        var ocupacionesTask = _registrarUsuariosService.GetOcupaciones();
        var interesesTask = _registrarUsuariosService.GetIntereses();

        await Task.WhenAll(paisesTask, tiposUsuarioTask, ocupacionesTask, interesesTask);

        vm.Countries = paisesTask.Result
            .Select(c => new SelectListItem(c.name ?? "", c.country_id.ToString()))
            .ToList();

        vm.UserTypes = tiposUsuarioTask.Result
            .Select(t => new SelectListItem(Titlecase(t.name), t.user_type_id.ToString()))
            .ToList();

        vm.Occupations = ocupacionesTask.Result
            .Select(o => new SelectListItem(Titlecase(o.name), o.occupation_id.ToString()))
            .ToList();

        vm.Interests = interesesTask.Result
            .Select(i => new InterestOption(i.interest_id, i.name ?? ""))
            .ToList();
    }

    private static string Titlecase(string? value) =>
        string.IsNullOrEmpty(value) ? "" : SpanishTextInfo.ToTitleCase(value);
}
