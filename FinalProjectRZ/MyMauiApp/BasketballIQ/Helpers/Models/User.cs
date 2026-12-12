using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

/// <summary>טבלת המשתמשים. הסיסמה נשמרת כ-Hash עם Salt ולא כטקסט.</summary>
[SQLite.Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int UserID { get; set; }

    [NotNull]
    public string FullName { get; set; } = string.Empty;

    [Unique, NotNull]
    public string Username { get; set; } = string.Empty;

    [Unique, NotNull]
    public string Email { get; set; } = string.Empty;

    /// <summary>סוג המשתמש כפי שנבחר בהרשמה (שופט / מאמן / שחקן / חובב).</summary>
    public string UserType { get; set; } = string.Empty;

    /// <summary>הרשאה: Guest / Registered / Admin.</summary>
    [Indexed, NotNull]
    public string Role { get; set; } = UserRoles.Registered;

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;

    [NotNull]
    public string Salt { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // --- מאפיינים מחושבים לתצוגה בלבד ---
    [Ignore]
    public bool IsAdmin => Role == UserRoles.Admin;

    [Ignore]
    public string RoleDisplayName => Role switch
    {
        UserRoles.Admin => "מנהל",
        UserRoles.Registered => "רשום",
        _ => "אורח"
    };
}