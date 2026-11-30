namespace BasketballIQ.Models;

public class QuestionModel
{
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string RuleReference { get; set; } = string.Empty;
    public int CategoryID { get; set; }
    public List<AnswerModel> Answers { get; set; } = new();
}