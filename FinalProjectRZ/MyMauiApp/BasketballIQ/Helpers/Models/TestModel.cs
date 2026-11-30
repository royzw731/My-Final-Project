namespace BasketballIQ.Models;

public class TestModel
{
    public int TestID { get; set; }
    public string TestName { get; set; } = string.Empty;
    public int NumberOfQuestions { get; set; }
    public int TimeLimit { get; set; }

    public string QuestionsText => $"{NumberOfQuestions} שאלות";
    public string TimeLimitText => $"{TimeLimit} דקות";
}