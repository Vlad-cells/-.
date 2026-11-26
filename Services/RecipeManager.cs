using RecipeManagerApp.Models;

namespace RecipeManagerApp.Services;

/// <summary>
/// Бізнес-логіка кулінарної книги: зберігання та пошук рецептів.
/// </summary>
public class RecipeManager
{
    private readonly List<Recipe> _recipes = new();

    public IReadOnlyList<Recipe> Recipes => _recipes.AsReadOnly();

    public bool AddRecipe(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        foreach (Recipe existing in _recipes)
        {
            if (string.Equals(existing.NameUk, recipe.NameUk, StringComparison.OrdinalIgnoreCase)
                || string.Equals(existing.NameEn, recipe.NameEn, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        _recipes.Add(recipe);
        return true;
    }

    public IReadOnlyList<Ingredient> GetUniqueIngredients()
    {
        var unique = new Dictionary<string, Ingredient>(StringComparer.OrdinalIgnoreCase);

        foreach (Recipe recipe in _recipes)
        {
            foreach (RecipeIngredient item in recipe.Ingredients)
            {
                unique.TryAdd(item.Ingredient.NameUk, item.Ingredient);
            }
        }

        return unique.Values
            .OrderBy(ingredient => ingredient.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public List<Recipe> FindRecipes(
        double maxCalories,
        MealType? mealType = null,
        IReadOnlyCollection<string>? ingredientNames = null,
        string? search = null)
    {
        if (maxCalories < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxCalories), "Ліміт калорій не може бути від'ємним.");
        }

        var result = new List<Recipe>();

        foreach (Recipe recipe in _recipes)
        {
            bool withinCalories = recipe.CalculateTotalCalories() <= maxCalories;
            bool matchesMeal = mealType is null || recipe.MealType == mealType.Value;
            bool matchesIngredients = MatchesIngredients(recipe, ingredientNames);
            bool matchesSearch = MatchesSearch(recipe, search);

            if (withinCalories && matchesMeal && matchesIngredients && matchesSearch)
            {
                result.Add(recipe);
            }
        }

        return result;
    }

    private static bool MatchesSearch(Recipe recipe, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return true;
        }

        return recipe.NameUk.Contains(search, StringComparison.CurrentCultureIgnoreCase)
               || recipe.NameEn.Contains(search, StringComparison.CurrentCultureIgnoreCase);
    }

    private static bool MatchesIngredients(Recipe recipe, IReadOnlyCollection<string>? ingredientNames)
    {
        if (ingredientNames is null || ingredientNames.Count == 0)
        {
            return true;
        }

        foreach (string required in ingredientNames)
        {
            bool found = false;
            foreach (RecipeIngredient item in recipe.Ingredients)
            {
                if (string.Equals(item.Ingredient.NameUk, required, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(item.Ingredient.NameEn, required, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(item.Ingredient.Name, required, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                return false;
            }
        }

        return true;
    }
}
