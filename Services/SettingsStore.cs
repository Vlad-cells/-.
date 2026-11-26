using System.IO;
using Newtonsoft.Json;

namespace RecipeManagerApp.Services;

public static class SettingsStore
{
    private static string FilePath => Path.Combine(AppContext.BaseDirectory, "ui-settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return new AppSettings();
            }

            string json = File.ReadAllText(FilePath);
            return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
        File.WriteAllText(FilePath, json);
    }
}
