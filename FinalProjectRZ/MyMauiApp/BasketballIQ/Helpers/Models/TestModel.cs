using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת המבחנים.</summary>
[SQLite.Table("Tests")]
public class TestModel
{
    [PrimaryKey, AutoIncrement]
    public int TestID { get; set; }

    [NotNull]
    public string TestName { get; set; } = string.Empty;

    public int NumberOfQuestions { get; set; }

    /// <summary>מגבלת זמן בדקות.</summary>
    public int TimeLimit { get; set; }

    [Ignore]
    public string QuestionsText => $"{NumberOfQuestions} שאלות";

    [Ignore]
    public string TimeLimitText => $"{TimeLimit} דקות";
}