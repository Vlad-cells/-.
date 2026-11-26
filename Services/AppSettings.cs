namespace RecipeManagerApp.Services;

public sealed class AppSettings
{
    public string Language { get; set; } = "uk";
    public string Theme { get; set; } = "light";
    public string Accent { get; set; } = "#C45C26";
    public double FontSize { get; set; } = 14;
    public bool ShowPhotos { get; set; } = true;
    public int PageSize { get; set; } = 18;
}
