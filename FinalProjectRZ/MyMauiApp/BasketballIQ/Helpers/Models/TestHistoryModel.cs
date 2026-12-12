namespace BasketballIQ.Models;

/// <summary>מודל לא טבלאי: שורה בהיסטוריית המבחנים (מחושב מ-TestAttempts + Tests).</summary>
public class TestHistoryModel
{
    public string TestName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int Score { get; set; }
}