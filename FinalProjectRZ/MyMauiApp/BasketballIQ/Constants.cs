using SQLite;

namespace BasketballIQ;

public static class Constants
{
    public const string DatabaseFilename = "BasketballIQ.db3";

    public const SQLiteOpenFlags Flags =
    
        SQLiteOpenFlags.ReadWrite |
  
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

  
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}