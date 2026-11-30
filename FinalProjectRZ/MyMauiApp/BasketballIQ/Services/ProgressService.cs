using BasketballIQ.Models;

namespace BasketballIQ.Services;

public class ProgressService
{
    private const string FileName = "answers";

    private readonly QuestionBankService _bank;
    private readonly List<AnswerRecord> _answers = LocalStorage.Load<AnswerRecord>(FileName);

    public ProgressService(QuestionBankService bank) => _bank = bank;

    public void RecordAnswer(AnswerRecord record)
    {
        _answers.Add(record);
        LocalStorage.Save(FileName, _answers);
    }

    public ProgressStats GetStats(string username)
    {
        var mine = _answers.Where(a => a.Username == username).ToList();
        var stats = new ProgressStats { AnsweredQuestions = mine.Count };

        if (mine.Count == 0) return stats;

        stats.SuccessPercentage = Math.Round(mine.Count(a => a.IsCorrect) * 100.0 / mine.Count);

        var mastered = mine.Where(a => a.IsCorrect).Select(a => a.QuestionID).Distinct().Count();
        stats.OverallProgress = Math.Min(1.0, mastered / (double)_bank.Questions.Count);

        foreach (var group in mine.GroupBy(a => a.CategoryID))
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