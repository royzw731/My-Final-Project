using BasketballIQ.Models;

namespace BasketballIQ.Services;

/// <summary>שמירת תשובות התרגול וחישוב ההתקדמות האמיתית של כל משתמש.</summary>
public class ProgressService
{
    private const string FileName = "answers";

    private readonly QuestionBankService _bank;
    private readonly List<UserAnswer> _answers = LocalStorage.Load<UserAnswer>(FileName);

    public ProgressService(QuestionBankService bank) => _bank = bank;

    public void RecordAnswer(UserAnswer record)
    {
        _answers.Add(record);
        LocalStorage.Save(FileName, _answers);
    }

    public ProgressStats GetStats(int userId)
    {
        var mine = _answers.Where(a => a.UserID == userId).ToList();
        var stats = new ProgressStats { AnsweredQuestions = mine.Count };

        if (mine.Count == 0) return stats;

        // אחוז ההצלחה = תשובות נכונות מתוך כלל התשובות
        stats.SuccessPercentage = Math.Round(mine.Count(a => a.IsCorrect) * 100.0 / mine.Count);

        // התקדמות כללית = אחוז השאלות במאגר שנענו נכון לפחות פעם אחת
        var mastered = mine.Where(a => a.IsCorrect).Select(a => a.QuestionID).Distinct().Count();
        stats.OverallProgress = Math.Min(1.0, mastered / (double)_bank.Questions.Count);

        // נושא חזק/חלש: נבדק רק אם נענו בו לפחות 2 שאלות
        foreach (var group in mine.GroupBy(a => _bank.Questions.FirstOrDefault(q => q.QuestionID == a.QuestionID)?.CategoryID ?? 0))
        {
            if (group.Count() < 2) continue;
            var percent = group.Count(a => a.IsCorrect) * 100.0 / group.Count();
            var name = _bank.GetCategoryName(group.Key);
            if (percent >= 70) stats.StrongTopics.Add(name);
            else stats.WeakTopics.Add(name);
        }

        return stats;
    }
}