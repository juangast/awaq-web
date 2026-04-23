namespace web.Models;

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
}
