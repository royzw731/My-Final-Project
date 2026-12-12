namespace BasketballIQ.Models;

/// <summary>אפשרויות המיון של שאלות במסך התרגול.</summary>
public enum QuestionSortOption
{
    Default,
    Difficulty,
    Alphabetical
}

/// <summary>מודל עזר: קריטריוני חיפוש וסינון שאלות (מוגש ל-ViewModel כאובייקט אחד).</summary>
public class QuestionFilterCriteria
{
    public string SearchText { get; set; } = string.Empty;
    public int? SelectedCategoryID { get; set; }
    public QuestionSortOption SortBy { get; set; } = QuestionSortOption.Default;
}