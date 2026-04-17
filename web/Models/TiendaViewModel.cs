namespace web.Models;

public class TiendaViewModel
{
    public int Coins { get; set; }
    public List<SkinCardViewModel> Skins { get; set; } = new();
    public string? ToastKind { get; set; }
    public string? ToastMessage { get; set; }
}

public class SkinCardViewModel
{
    public int SkinId { get; set; }
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int Price { get; set; }
    public string ButtonLabel { get; set; } = "";
    public string ButtonCssClass { get; set; } = "";
    public string Action { get; set; } = "none";
    public bool ShowLockIcon { get; set; }
    public bool IsDisabled { get; set; }

    public static SkinCardViewModel FromSkin(SkinViewModel skin, int currentCoins)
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
}
