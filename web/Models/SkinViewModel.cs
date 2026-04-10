namespace web.Models;

public class SkinViewModel
{
    public int SkinId { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int Price { get; set; }
    public int Owned { get; set; }
    public int Equipped { get; set; }
}
