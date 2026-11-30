namespace BasketballIQ.Models;

public class VideoModel
{
    public int VideoID { get; set; }
    public string VideoTitle { get; set; } = string.Empty;
    public string VideoURL { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryID { get; set; }
}