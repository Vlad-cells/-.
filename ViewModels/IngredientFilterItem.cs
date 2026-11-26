using RecipeManagerApp.Models;

namespace RecipeManagerApp.ViewModels;

public sealed class IngredientFilterItem : ObservableObject
{
    private bool _isSelected;

    public IngredientFilterItem(Ingredient ingredient, Action onChanged)
    {
        Ingredient = ingredient;
        Changed = onChanged;
    }

    public Ingredient Ingredient { get; }

    public string Key => Ingredient.NameUk;

    public string Name => Ingredient.Name;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
            {
                return;
            }

            SetProperty(ref _isSelected, value);
            Changed();
        }
    }

    public void RefreshName() => OnPropertyChanged(nameof(Name));

    private Action Changed { get; }
}
