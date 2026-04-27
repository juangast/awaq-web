using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
using System.Text.Json;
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
        return View(await BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(RegistrarViewModel vm)
    {
        if (vm.Confirmed)
        {
            if (TempData["PendingForm"] is not string json)
                return RedirectToAction(nameof(Registrar));

            var form = JsonSerializer.Deserialize<UsuarioRegistro>(json)!;

            try
            {
                var newId = await _registrarUsuariosService.RegisterPostulant(form);
                TempData["RegistrarSuccess"] = $"Cuenta creada exitosamente (ID {newId}).";
                return RedirectToAction(nameof(Registrar));
            }
            catch (Exception ex)
            {
                TempData["RegistrarError"] = ex.Message;
                return View(await BuildViewModel(form));
            }
        }

        if (!ModelState.IsValid)
            return View(await BuildViewModel(vm.Form));

        TempData["PendingForm"] = JsonSerializer.Serialize(vm.Form);
        var withModal = await BuildViewModel(vm.Form);
        withModal.ShowConfirmModal = true;
        return View(withModal);
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(int countryId)
    {
        var cities = await _registrarUsuariosService.GetCiudadesByPais(countryId);
        return Json(cities);
    }

    private async Task<RegistrarViewModel> BuildViewModel(UsuarioRegistro? form = null)
    {
        var textInfo = CultureInfo.GetCultureInfo("es-MX").TextInfo;

        var paisesTask = _registrarUsuariosService.GetPaises();
        var tiposTask = _registrarUsuariosService.GetTiposUsuario();
        var ocupacionesTask = _registrarUsuariosService.GetOcupaciones();
        var interesesTask = _registrarUsuariosService.GetIntereses();

        await Task.WhenAll(paisesTask, tiposTask, ocupacionesTask, interesesTask);

        return new RegistrarViewModel
        {
            Form = form ?? new UsuarioRegistro { ComoTeEnteraste = "Redes sociales" },
            Countries = paisesTask.Result
                .Select(p => new SelectListItem(p.name, p.country_id.ToString()))
                .ToList(),
            UserTypes = tiposTask.Result
                .Select(t => new SelectListItem(textInfo.ToTitleCase(t.name ?? ""), t.user_type_id.ToString()))
                .ToList(),
            Occupations = ocupacionesTask.Result
                .Select(o => new SelectListItem(textInfo.ToTitleCase(o.name ?? ""), o.occupation_id.ToString()))
                .ToList(),
            Interests = interesesTask.Result
                .Select(i => new InterestOption(i.interest_id, i.name ?? ""))
                .ToList()
        };
    }
}
