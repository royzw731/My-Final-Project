using System.Net.Mail;
using System.Text.RegularExpressions;
using BasketballIQ.Models;

namespace BasketballIQ.Services;

public record AuthResult(bool Success, string Message, UserAccount? User = null);

public class UserService
{
    private const string FileName = "users";
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(1);

    private readonly List<UserAccount> _users = LocalStorage.Load<UserAccount>(FileName);
    private readonly Dictionary<string, (int Count, DateTime LockedUntil)> _failed =
        new(StringComparer.OrdinalIgnoreCase);

    public UserAccount? FindByUsername(string username) =>
        _users.FirstOrDefault(u => string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

    public AuthResult Register(string fullName, string username, string email, string password, string userType)
    {
        fullName = fullName.Trim();
        username = username.Trim();
        email = email.Trim();

        if (fullName.Length < 2) return Fail("יש להזין שם מלא");
        if (!Regex.IsMatch(username, @"^[A-Za-z0-9_\u0590-\u05FF]{3,20}$"))
            return Fail("שם משתמש חייב להכיל 3–20 תווים (אותיות, ספרות או _)");
        if (!IsValidEmail(email)) return Fail("כתובת הדואר האלקטרוני אינה תקינה");

        var passwordError = ValidatePassword(password);
        if (passwordError is not null) return Fail(passwordError);

        if (FindByUsername(username) is not null) return Fail("שם המשתמש כבר קיים במערכת");
        if (_users.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            return Fail("כתובת הדואר האלקטרוני כבר רשומה במערכת");

        var (hash, salt) = PasswordHasher.Hash(password);
        var user = new UserAccount
        {
            UserID = _users.Count == 0 ? 1 : _users.Max(u => u.UserID) + 1,
            FullName = fullName,
            Username = username,
            Email = email,
            UserType = userType,
            PasswordHash = hash,
            Salt = salt
        };

        _users.Add(user);
        Save();
        return new AuthResult(true, string.Empty, user);
    }

    public AuthResult Login(string username, string password)
    {
        username = username.Trim();

        if (_failed.TryGetValue(username, out var f) && f.LockedUntil > DateTime.Now)
        {
            var seconds = (int)(f.LockedUntil - DateTime.Now).TotalSeconds + 1;
            return Fail($"יותר מדי ניסיונות כושלים. נסו שוב בעוד {seconds} שניות");
        }

        var user = FindByUsername(username);
        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
        {
            RegisterFailure(username);
            return Fail("שם משתמש או סיסמה שגויים");
        }

        _failed.Remove(username);
        return new AuthResult(true, string.Empty, user);
    }

    public AuthResult UpdateDetails(UserAccount user, string fullName, string email)
    {
        fullName = fullName.Trim();
        email = email.Trim();

        if (fullName.Length < 2) return Fail("יש להזין שם מלא");
        if (!IsValidEmail(email)) return Fail("כתובת הדואר האלקטרוני אינה תקינה");
        if (_users.Any(u => u.UserID != user.UserID && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            return Fail("כתובת הדואר האלקטרוני כבר רשומה במערכת");

        user.FullName = fullName;
        user.Email = email;
        Save();
        return new AuthResult(true, "הפרטים נשמרו בהצלחה", user);
    }

    public AuthResult ChangePassword(UserAccount user, string currentPassword, string newPassword)
    {
        if (!PasswordHasher.Verify(currentPassword, user.PasswordHash, user.Salt))
            return Fail("הסיסמה הנוכחית שגויה");

        var error = ValidatePassword(newPassword);
        if (error is not null) return Fail(error);

        var (hash, salt) = PasswordHasher.Hash(newPassword);
        user.PasswordHash = hash;
        user.Salt = salt;
        Save();
        return new AuthResult(true, "הסיסמה שונתה בהצלחה", user);
    }

    private static string? ValidatePassword(string password)
    {
        if (password.Length < 6) return "הסיסמה חייבת להכיל לפחות 6 תווים";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return "הסיסמה חייבת להכיל לפחות אות אחת וספרה אחת";
        return null;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email && email.IndexOf('@') < email.LastIndexOf('.');
        }
        catch
        {
            return false;
        }
    }

    private void RegisterFailure(string username)
    {
        _failed.TryGetValue(username, out var f);
        var count = f.Count + 1;
        _failed[username] = count >= MaxFailedAttempts
            ? (0, DateTime.Now + LockDuration)
            : (count, DateTime.MinValue);
    }

    private void Save() => LocalStorage.Save(FileName, _users);
    private static AuthResult Fail(string message) => new(false, message);
}