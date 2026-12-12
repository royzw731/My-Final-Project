namespace BasketballIQ.Models;

/// <summary>הגדרות משתמש (נשמרות ב-Preferences של MAUI, לא בטבלה).</summary>
public class UserPreferences
{
    public bool IsDarkMode { get; set; } = false;
    public bool ShowExplanationAfterAnswer { get; set; } = true;
}