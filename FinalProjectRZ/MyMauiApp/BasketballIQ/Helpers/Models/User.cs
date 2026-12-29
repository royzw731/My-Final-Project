using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasketballIQ.Models;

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

    public string UserType { get; set; } = string.Empty;

    [Indexed, NotNull]
    public string Role { get; set; } = UserRoles.Registered;

    public bool IsBlocked { get; set; }

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;

    [NotNull]
    public string Salt { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Ignore]
    public bool IsAdmin => Role == UserRoles.Admin;

    [Ignore]
    public string RoleDisplayName => Role switch
    {
        UserRoles.Admin => "מנהל",
        UserRoles.Registered => "רשום",
        _ => "אורח"
    };

    [Ignore]
    public string StatusText => IsBlocked ? "חסום" : "פעיל";
}