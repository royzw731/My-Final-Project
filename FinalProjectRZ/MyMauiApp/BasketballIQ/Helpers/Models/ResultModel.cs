namespace BasketballIQ.Models;

public class ResultModel
{
    public int Score { get; set; }
    public int CorrectAnswers { get; set; }
    public int IncorrectAnswers { get; set; }
    public double Percentage { get; set; }
}