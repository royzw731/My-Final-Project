using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת סרטוני ההדרכה. מפתח זר: CategoryID → Categories.</summary>
[SQLite.Table("Videos")]
public class VideoModel
{
    [PrimaryKey, AutoIncrement]
    public int VideoID { get; set; }

    [NotNull]
    public string VideoTitle { get; set; } = string.Empty;

    [NotNull]
    public string VideoURL { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Indexed]
    public int CategoryID { get; set; }
}