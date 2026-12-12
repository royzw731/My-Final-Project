using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>
/// טבלת התשובות שהמשתמש נתן (בתרגול או במבחן). ממנה מחושבת ההתקדמות האישית.
/// AttemptID ריק (null) כשהתשובה ניתנה בתרגול ולא במבחן.
/// </summary>
[SQLite.Table("UserAnswers")]
public class UserAnswer
{
    [PrimaryKey, AutoIncrement]
    public int UserAnswerID { get; set; }

    [Indexed, NotNull]
    public int UserID { get; set; }

    [Indexed, NotNull]
    public int QuestionID { get; set; }

    public int AnswerID { get; set; }

    public int? AttemptID { get; set; }

    public bool IsCorrect { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.Now;
}