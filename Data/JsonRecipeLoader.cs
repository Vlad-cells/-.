using System.IO;
using Newtonsoft.Json;
using RecipeManagerApp.Models;
using RecipeManagerApp.Services;

namespace RecipeManagerApp.Data;

/// <summary>
/// Завантажує додаткові рецепти з JSON-файлу (бібліотека Newtonsoft.Json з NuGet).
/// </summary>
public static class JsonRecipeLoader
{
    public static void LoadFromFile(RecipeManager manager, string relativePath)
    {
        string fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, relativePath));
        if (!File.Exists(fullPath))
        {
            return;
        }

        string json = File.ReadAllText(fullPath);
        List<RecipeJsonDto>? items = JsonConvert.DeserializeObject<List<RecipeJsonDto>>(json);
        if (items is null)
        {
            return;
        }

        foreach (RecipeJsonDto dto in items)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.MealType))
            {
                continue;
            }

            if (!Enum.TryParse(dto.MealType, ignoreCase: true, out MealType mealType))
            {
                continue;
            }

            var recipe = new Recipe(
                dto.Name,
                mealType,
                dto.ImagePath ?? string.Empty,
                dto.CookingTimeMinutes <= 0 ? 20 : dto.CookingTimeMinutes,
                dto.Servings <= 0 ? 1 : dto.Servings);

            if (dto.Ingredients is not null)
            {
                foreach (IngredientJsonDto ingredientDto in dto.Ingredients)
                {
                    var ingredient = new Ingredient(ingredientDto.Name, ingredientDto.CaloriesPer100g);
                    recipe.AddIngredient(ingredient, ingredientDto.WeightGrams);
                }
            }

            if (dto.InstructionSteps is not null)
            {
                foreach (string step in dto.InstructionSteps)
                {
                    recipe.AddInstructionStep(step);
                }
            }

            manager.AddRecipe(recipe);
        }
    }

    private sealed class RecipeJsonDto
    {
        public string Name { get; set; } = string.Empty;
        public string MealType { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public int CookingTimeMinutes { get; set; }
        public int Servings { get; set; }
        public List<IngredientJsonDto>? Ingredients { get; set; }
        public List<string>? InstructionSteps { get; set; }
    }

    private sealed class IngredientJsonDto
    {
        public string Name { get; set; } = string.Empty;
        public double CaloriesPer100g { get; set; }
        public double WeightGrams { get; set; }
    }
}
