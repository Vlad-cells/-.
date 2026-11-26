using System.Windows;
using System.Windows.Media;

namespace RecipeManagerApp.Services;

public static class ThemeService
{
    public static void Apply(string theme, string accentHex, double fontSize)
    {
        if (Application.Current?.Resources is null)
        {
            return;
        }

        string file = theme switch
        {
            "dark" => "Themes/Dark.xaml",
            "ocean" => "Themes/Ocean.xaml",
            "berry" => "Themes/Berry.xaml",
            "contrast" => "Themes/Contrast.xaml",
            _ => "Themes/Light.xaml"
        };

        var dict = new ResourceDictionary { Source = new Uri(file, UriKind.Relative) };
        Application.Current.Resources.MergedDictionaries.Clear();
        Application.Current.Resources.MergedDictionaries.Add(dict);

        try
        {
            Color color = (Color)ColorConverter.ConvertFromString(accentHex);
            Application.Current.Resources["AccentBrush"] = new SolidColorBrush(color);
        }
        catch
        {
            // keep theme accent
        }

        if (Application.Current.MainWindow is not null)
        {
            Application.Current.MainWindow.FontSize = fontSize;
        }
    }
}
