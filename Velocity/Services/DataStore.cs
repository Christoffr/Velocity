using System.IO;
using System.Text.Json;
using Velocity.Models;

namespace Velocity.Services;

public static class DataStore
{
    public static string FilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Velocity",
        "data.json");

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static AppData Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppData>(File.ReadAllText(FilePath)) ?? new AppData();
        }
        catch
        {
            // Corrupt or unreadable file: start fresh instead of crashing
        }
        // First run: show the example project
        return ExampleData.Create();
    }

    public static void Save(AppData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(data, Options));
    }
}
