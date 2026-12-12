using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת התשובות האפשריות. מפתח זר: QuestionID → Questions.</summary>
[SQLite.Table("Answers")]
public class AnswerModel
{
    [PrimaryKey, AutoIncrement]
    public int AnswerID { get; set; }

    [Indexed, NotNull]
    public int QuestionID { get; set; }

    [NotNull]
    public string AnswerText { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}