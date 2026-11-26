namespace RecipeManagerApp.ViewModels;

public sealed class OptionItem
{
    public OptionItem(string id, string title)
    {
        Id = id;
        Title = title;
    }

    public string Id { get; }

    public string Title { get; }

    public override string ToString() => Title;
}
