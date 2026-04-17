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

    public async Task<IActionResult> Tienda()
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;

        var skins = await _tiendaService.GetSkinsByPostulant(postulantId);
        var coins = await _tiendaService.GetCoinsByPostulant(postulantId);

        var model = new TiendaViewModel
        {
            Coins = coins.coins,
            Skins = skins.Select(s => SkinCardViewModel.FromSkin(s, coins.coins)).ToList(),
            ToastKind = TempData["ToastKind"] as string,
            ToastMessage = TempData["ToastMessage"] as string
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> BuySkin(int skinId)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 0;
        try
        {
            await _tiendaService.BuySkin(postulantId, skinId);
            TempData["ToastKind"] = "purchase";
        }
        catch (Exception ex)
        {
            TempData["ToastKind"] = "error";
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
            TempData["ToastKind"] = "equip";
        }
        catch (Exception ex)
        {
            TempData["ToastKind"] = "error";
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
