using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת הקטגוריות (נושאים) בחוקת הכדורסל.</summary>
[SQLite.Table("Categories")]
public class CategoryModel
{
    [PrimaryKey, AutoIncrement]
    public int CategoryID { get; set; }

    [Unique, NotNull]
    public string CategoryName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>אייקון להצגה בלבד – לא נשמר בטבלה.</summary>
    [Ignore]
    public string Icon { get; set; } = "🏀";
}