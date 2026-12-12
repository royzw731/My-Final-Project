namespace BasketballIQ.Models;

public enum QuestionSortOption
{
    Default,
    Difficulty,
    Alphabetical
}

public class QuestionFilterCriteria
{
    public string SearchText { get; set; } = string.Empty;
    public int? SelectedCategoryID { get; set; }
    public QuestionSortOption SortBy { get; set; } = QuestionSortOption.Default;
}