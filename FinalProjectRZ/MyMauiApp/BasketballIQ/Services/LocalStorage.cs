using System.Text.Json;

namespace BasketballIQ.Services;

public static class LocalStorage
{
    private static string PathFor(string name) => Path.Combine(FileSystem.AppDataDirectory, name + ".json");

    public static List<T> Load<T>(string name)
    {
        try
        {
            var path = PathFor(name);
            if (!File.Exists(path)) return new List<T>();
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path)) ?? new List<T>();
        }
        catch
        {
            return new List<T>();
        }
    }

    public static void Save<T>(string name, List<T> items)
    {
        File.WriteAllText(PathFor(name), JsonSerializer.Serialize(items));
    }
}