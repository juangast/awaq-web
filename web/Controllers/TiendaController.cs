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

    [HttpGet]
    public async Task<IActionResult> GetCoins()
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        var coins = await _tiendaService.GetCoinsByPostulant(postulantId);
        return Json(coins);
    }

    public class BuySkinRequest
    {
        public int skin_id { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> BuySkin([FromBody] BuySkinRequest req)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        try
        {
            var coins = await _tiendaService.BuySkin(postulantId, req.skin_id);
            return Json(coins);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    public class EquipSkinRequest
    {
        public int skin_id { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> EquipSkin([FromBody] EquipSkinRequest req)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        var selectedSkinId = await _tiendaService.EquipSkin(postulantId, req.skin_id);
        return Json(new { selected_skin_id = selectedSkinId });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}