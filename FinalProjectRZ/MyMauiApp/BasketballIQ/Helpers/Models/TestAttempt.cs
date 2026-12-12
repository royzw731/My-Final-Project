using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת ניסיונות מבחן – כל פעם שמשתמש ביצע מבחן. מפתחות זרים: UserID, TestID.</summary>
[SQLite.Table("TestAttempts")]
public class TestAttempt
{
    [PrimaryKey, AutoIncrement]
    public int AttemptID { get; set; }

    [Indexed, NotNull]
    public int UserID { get; set; }

    [Indexed, NotNull]
    public int TestID { get; set; }

    public int Score { get; set; }
    public DateTime StartTime { get; set; } = DateTime.Now;
    public DateTime? EndTime { get; set; }
}