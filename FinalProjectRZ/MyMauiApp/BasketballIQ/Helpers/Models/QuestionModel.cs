using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת השאלות. מפתח זר: CategoryID → Categories.</summary>
[SQLite.Table("Questions")]
public class QuestionModel
{
    [PrimaryKey, AutoIncrement]
    public int QuestionID { get; set; }

    [NotNull]
    public string QuestionText { get; set; } = string.Empty;

    public string Difficulty { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string RuleReference { get; set; } = string.Empty;

    [Indexed, NotNull]
    public int CategoryID { get; set; }

    /// <summary>התשובות מוגשות יחד עם השאלה לתצוגה; בבסיס הנתונים הן בטבלת Answers.</summary>
    [Ignore]
    public List<AnswerModel> Answers { get; set; } = new();
}