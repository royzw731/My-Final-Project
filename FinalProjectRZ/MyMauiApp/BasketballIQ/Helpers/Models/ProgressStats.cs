namespace BasketballIQ.Models;

/// <summary>DTO: נתוני ההתקדמות של משתמש. מחושבים מהתשובות ואינם נשמרים בטבלה.</summary>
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