using RecipeManagerApp.Services;

namespace RecipeManagerApp.Models;

public class Recipe
{
    private string _nameUk = string.Empty;
    private string _nameEn = string.Empty;
    private string _imagePath = string.Empty;
    private readonly List<RecipeIngredient> _ingredients = new();
    private readonly List<(string Uk, string En)> _instructionSteps = new();

    public Recipe(
        string name,
        MealType mealType,
        string imagePath = "",
        int cookingTimeMinutes = 20,
        int servings = 1,
        string? nameEn = null)
    {
        NameUk = name;
        NameEn = nameEn ?? name;
        MealType = mealType;
        ImagePath = imagePath;
        CookingTimeMinutes = cookingTimeMinutes;
        Servings = servings;
    }

    public string NameUk
    {
        get => _nameUk;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Назва рецепта не може бути порожньою.", nameof(value));
            }

            _nameUk = value.Trim();
        }
    }

    public string NameEn
    {
        get => string.IsNullOrWhiteSpace(_nameEn) ? _nameUk : _nameEn;
        set => _nameEn = string.IsNullOrWhiteSpace(value) ? _nameUk : value.Trim();
    }

    public string Name => Loc.IsEnglish ? NameEn : NameUk;

    public MealType MealType { get; set; }

    public string MealTypeName => MealType.ToDisplay();

    public int CookingTimeMinutes { get; set; }

    public int Servings { get; set; }

    public string TimeText => $"{CookingTimeMinutes} {Loc.T("Min")}";

    public string ServingsText => Loc.IsEnglish
        ? (Servings == 1 ? "1 serving" : $"{Servings} servings")
        : (Servings == 1 ? "1 порція" : $"{Servings} порції");

    public string ImagePath
    {
        get => _imagePath;
        set => _imagePath = value?.Trim() ?? string.Empty;
    }

    public IReadOnlyList<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();

    public IReadOnlyList<RecipeStep> InstructionSteps
    {
        get
        {
            var steps = new List<RecipeStep>();
            for (int i = 0; i < _instructionSteps.Count; i++)
            {
                string text = Loc.IsEnglish ? _instructionSteps[i].En : _instructionSteps[i].Uk;
                steps.Add(new RecipeStep(i + 1, text));
            }

            return steps;
        }
    }

    public string Instruction => string.Join(" ", InstructionSteps.Select(step => step.Text));

    public void AddIngredient(RecipeIngredient recipeIngredient)
    {
        ArgumentNullException.ThrowIfNull(recipeIngredient);
        _ingredients.Add(recipeIngredient);
    }

    public void AddIngredient(Ingredient ingredient, double weightGrams)
    {
        AddIngredient(new RecipeIngredient(ingredient, weightGrams));
    }

    public void AddInstructionStep(string step) => AddInstructionStep(step, step);

    public void AddInstructionStep(string stepUk, string stepEn)
    {
        if (string.IsNullOrWhiteSpace(stepUk))
        {
            throw new ArgumentException("Крок інструкції не може бути порожнім.", nameof(stepUk));
        }

        _instructionSteps.Add((stepUk.Trim(), string.IsNullOrWhiteSpace(stepEn) ? stepUk.Trim() : stepEn.Trim()));
    }

    public double CalculateTotalCalories()
    {
        double total = 0;
        foreach (RecipeIngredient item in _ingredients)
        {
            total += item.CalculateCalories();
        }

        return total;
    }

    public double TotalCalories => CalculateTotalCalories();

    public string CaloriesText => $"{TotalCalories:0} {Loc.T("Kcal")}";

    public override string ToString() => $"{Name} [{MealTypeName}] — {CaloriesText}";
}
