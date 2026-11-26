using RecipeManagerApp.Services;

namespace RecipeManagerApp.Models;

/// <summary>
/// Інгредієнт у складі рецепта з конкретною вагою.
/// </summary>
public class RecipeIngredient
{
    private Ingredient _ingredient = null!;
    private double _weightGrams;

    public RecipeIngredient(Ingredient ingredient, double weightGrams)
    {
        Ingredient = ingredient;
        WeightGrams = weightGrams;
    }

    public Ingredient Ingredient
    {
        get => _ingredient;
        set => _ingredient = value ?? throw new ArgumentNullException(nameof(value), "Інгредієнт є обов'язковим.");
    }

    /// <summary>
    /// Вага інгредієнта в грамах.
    /// </summary>
    public double WeightGrams
    {
        get => _weightGrams;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Вага має бути більшою за нуль.");
            }

            _weightGrams = value;
        }
    }

    /// <summary>
    /// Калорійність цієї порції: калорії_на_100г * вага / 100.
    /// </summary>
    public double CalculateCalories()
    {
        return Ingredient.CaloriesPer100g * WeightGrams / 100.0;
    }

    public string WeightText => $"{WeightGrams:0} {Loc.T("Gram")}";

    public override string ToString() =>
        $"{Ingredient.Name}: {WeightText} ({CalculateCalories():0.##} {Loc.T("Kcal")})";
}
