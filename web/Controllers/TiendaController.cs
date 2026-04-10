using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using web.Models;
using web.Services;

namespace web.Controllers;

public class TiendaController : Controller
{
    private readonly ITiendaService _tiendaService;

    public TiendaController(ITiendaService tiendaService)
    {
        _tiendaService = tiendaService;
    }

    public IActionResult Tienda()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetSkins()
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        var skins = await _tiendaService.GetSkinsByPostulant(postulantId);
        return Json(skins);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}