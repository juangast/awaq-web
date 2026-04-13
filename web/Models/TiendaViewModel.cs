namespace web.Models;

public class TiendaViewModel
{
    public int Coins { get; set; }
    public List<SkinViewModel> Skins { get; set; }
    public string? PendingAction { get; set; }
    public int? PendingSkinId { get; set; }
}
