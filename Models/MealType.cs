using RecipeManagerApp.Services;

namespace RecipeManagerApp.Models;

public enum MealType
{
    Breakfast,
    Lunch,
    Dinner,
    Snack
}

public static class MealTypeExtensions
{
    public static string ToDisplay(this MealType mealType) => mealType switch
    {
        MealType.Breakfast => Loc.T("Breakfast"),
        MealType.Lunch => Loc.T("Lunch"),
        MealType.Dinner => Loc.T("Dinner"),
        MealType.Snack => Loc.T("Snack"),
        _ => mealType.ToString()
    };

    public static string ToUkrainian(this MealType mealType) => mealType.ToDisplay();
}
