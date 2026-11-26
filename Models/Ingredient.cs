using RecipeManagerApp.Services;

namespace RecipeManagerApp.Models;

public class Ingredient
{
    private string _nameUk = string.Empty;
    private string _nameEn = string.Empty;
    private double _caloriesPer100g;

    public Ingredient(string name, double caloriesPer100g)
        : this(name, name, caloriesPer100g)
    {
    }

    public Ingredient(string nameUk, string nameEn, double caloriesPer100g)
    {
        NameUk = nameUk;
        NameEn = nameEn;
        CaloriesPer100g = caloriesPer100g;
    }

    public string NameUk
    {
        get => _nameUk;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Назва інгредієнта не може бути порожньою.", nameof(value));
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

    public double CaloriesPer100g
    {
        get => _caloriesPer100g;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Калорійність не може бути від'ємною.");
            }

            _caloriesPer100g = value;
        }
    }

    public override string ToString() => $"{Name} ({CaloriesPer100g:0.##} {Loc.T("Kcal")} / 100 {Loc.T("Gram")})";
}
