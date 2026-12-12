namespace BasketballIQ.Models;

/// <summary>תוצאת פעולת הרשמה / התחברות / עדכון: הצלחה, הודעה ומשתמש.</summary>
public class AuthResult
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public User? AuthenticatedUser { get; set; }

    public static AuthResult Fail(string error) => new() { IsSuccess = false, ErrorMessage = error };
    public static AuthResult Ok(User user, string message = "") =>
        new() { IsSuccess = true, AuthenticatedUser = user, Message = message };
}