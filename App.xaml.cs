using System.Windows;
using RecipeManagerApp.Services;

namespace RecipeManagerApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        AppSettings settings = SettingsStore.Load();
        Loc.SetLanguage(settings.Language);
        ThemeService.Apply(settings.Theme, settings.Accent, settings.FontSize);
        base.OnStartup(e);
    }
}
