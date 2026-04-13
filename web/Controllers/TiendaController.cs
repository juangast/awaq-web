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

    public async Task<IActionResult> Tienda(string? confirm, int? skinId)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        var coins = await _tiendaService.GetCoinsByPostulant(postulantId);
        var skins = await _tiendaService.GetSkinsByPostulant(postulantId);

        var vm = new TiendaViewModel
        {
            Coins = coins.coins,
            Skins = skins
        };

        if (skinId.HasValue && (confirm == "buy" || confirm == "equip")
            && skins.Any(s => s.skin_id == skinId.Value))
        {
            vm.PendingAction = confirm;
            vm.PendingSkinId = skinId.Value;
        }

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> BuySkin(int skinId)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        try
        {
            await _tiendaService.BuySkin(postulantId, skinId);
            TempData["Toast"] = "purchase";
        }
        catch (Exception ex)
        {
            TempData["Toast"] = "error";
            TempData["ToastMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Tienda));
    }

    [HttpPost]
    public async Task<IActionResult> EquipSkin(int skinId)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        try
        {
            await _tiendaService.EquipSkin(postulantId, skinId);
            TempData["Toast"] = "equip";
        }
        catch (Exception ex)
        {
            TempData["Toast"] = "error";
            TempData["ToastMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Tienda));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}
