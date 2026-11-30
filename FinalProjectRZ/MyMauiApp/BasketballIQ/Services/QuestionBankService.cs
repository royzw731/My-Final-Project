using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.Services;

public class QuestionBankService
{
    public List<CategoryModel> Categories { get; } = SampleData.GetCategories();
    public List<QuestionModel> Questions { get; } = SampleData.GetQuestions();

    public string GetCategoryName(int categoryId) =>
        Categories.FirstOrDefault(c => c.CategoryID == categoryId)?.CategoryName ?? "אחר";

    public List<QuestionModel> GetQuestions(int categoryId)
    {
        var inCategory = Questions.Where(q => q.CategoryID == categoryId).ToList();
        return inCategory.Count > 0 ? inCategory : Questions.ToList();
    }
}