namespace BasketballIQ.Models;

public class AnswerModel
{
    public int AnswerID { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}