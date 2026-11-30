namespace BasketballIQ.Models;

public class AnswerRecord
{
    public string Username { get; set; } = string.Empty;
    public int QuestionID { get; set; }
    public int CategoryID { get; set; }
    public bool IsCorrect { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}

public class ProgressStats
{
    public int AnsweredQuestions { get; set; }
    public int CompletedTests { get; set; }
    public double AverageScore { get; set; }
    public double SuccessPercentage { get; set; }
    public double OverallProgress { get; set; }
    public List<TestHistoryModel> History { get; set; } = new();
    public List<string> StrongTopics { get; set; } = new();
    public List<string> WeakTopics { get; set; } = new();
}