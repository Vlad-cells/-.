using RecipeManagerApp.Models;

namespace RecipeManagerApp.ViewModels;

public sealed class MealFilterOption
{
    public MealFilterOption(string title, MealType? mealType)
    {
        Title = title;
        MealType = mealType;
    }

    public string Title { get; }

    public MealType? MealType { get; }

    public override string ToString() => Title;
}
