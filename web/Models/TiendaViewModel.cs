namespace web.Models;

public class TiendaViewModel
{
    public int Coins { get; set; }
    public List<SkinCardViewModel> Skins { get; set; } = new();
    public string? ToastKind { get; set; }
    public string? ToastMessage { get; set; }
}
