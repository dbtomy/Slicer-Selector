using System.Text.Json;

namespace SlicerSelector;

internal sealed class AppSettings
{
    public string DefaultSlicerPath { get; set; } = string.Empty;
    public List<SuffixRule> Rules { get; set; } =
    [
        new() { Suffix = "_KobraX" },
        new() { Suffix = "_Creator5" }
    ];
}

internal sealed class SuffixRule
{
    public string Suffix { get; set; } = string.Empty;
    public string ExecutablePath { get; set; } = string.Empty;
}

internal static class SettingsStore
{
    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SlicerSelector");

    public static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        if (!File.Exists(SettingsPath))
            return new AppSettings();

        var json = File.ReadAllText(SettingsPath);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(SettingsDirectory);
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsPath, json);
    }
}
