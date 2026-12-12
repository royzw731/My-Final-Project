using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.Services;

/// <summary>מקור הקטגוריות והשאלות. כרגע נתוני דוגמה; בהמשך ייטען מבנק השאלות האמיתי.</summary>
public class QuestionBankService
{
    public List<CategoryModel> Categories { get; } = SampleData.GetCategories();
    public List<QuestionModel> Questions { get; } = SampleData.GetQuestions();

    public QuestionBankService()
    {
        // קישור התשובות לשאלה שלהן (מפתח זר QuestionID)
        foreach (var q in Questions)
            foreach (var a in q.Answers)
                a.QuestionID = q.QuestionID;
    }

    public string GetCategoryName(int categoryId) =>
        Categories.FirstOrDefault(c => c.CategoryID == categoryId)?.CategoryName ?? "אחר";

    /// <summary>שאלות של נושא. אם אין עדיין שאלות בנושא, מוחזרות כל השאלות שבמאגר.</summary>
    public List<QuestionModel> GetQuestions(int categoryId)
    {
        var inCategory = Questions.Where(q => q.CategoryID == categoryId).ToList();
        return inCategory.Count > 0 ? inCategory : Questions.ToList();
    }
}