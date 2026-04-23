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
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 3;

        var skins = await _tiendaService.GetSkinsByPostulant(postulantId);
        var coins = await _tiendaService.GetCoinsByPostulant(postulantId);

        var model = new TiendaViewModel
        {
            Coins = coins.coins,
            Skins = skins.Select(s => BuildSkinCard(s, coins.coins)).ToList(),
            ToastKind = TempData["ToastKind"] as string,
            ToastMessage = TempData["ToastMessage"] as string
        };

        return View(model);
    }

    private static SkinCardViewModel BuildSkinCard(SkinViewModel skin, int currentCoins)
    {
        var card = new SkinCardViewModel
        {
            SkinId = skin.skin_id,
            Name = skin.name,
            ImageUrl = skin.image_url,
            Price = skin.price
        };

        if (skin.equipped == 1)
        {
            card.ButtonLabel = "Equipado";
            card.ButtonCssClass = "equipped";
            card.Action = "none";
            card.IsDisabled = true;
        }
        else if (skin.owned == 1)
        {
            card.ButtonLabel = "Comprado";
            card.ButtonCssClass = "owned";
            card.Action = "equip";
        }
        else if (skin.price > currentCoins)
        {
            card.ButtonLabel = "No te alcanza";
            card.ButtonCssClass = "locked";
            card.Action = "none";
            card.ShowLockIcon = true;
            card.IsDisabled = true;
        }
        else
        {
            card.ButtonLabel = "Comprar";
            card.ButtonCssClass = "";
            card.Action = "buy";
        }

        return card;
    }

    [HttpPost]
    public async Task<IActionResult> BuySkin(int skinId)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 3;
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
        return RedirectToAction("Tienda");
    }

    [HttpPost]
    public async Task<IActionResult> EquipSkin(int skinId)
    {
        var postulantId = HttpContext.Session.GetInt32("idUsuario") ?? 3;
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
        return RedirectToAction("Tienda");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}
