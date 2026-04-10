namespace web.Models;

public class SkinViewModel
{
    public int skin_id { get; set; }
    public string name { get; set; } = "";
    public string description { get; set; } = "";
    public string image_url { get; set; } = "";
    public int price { get; set; }
    public int owned { get; set; }
    public int equipped { get; set; }
}
