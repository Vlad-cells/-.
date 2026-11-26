using System.Collections.ObjectModel;
using System.Windows.Input;
using RecipeManagerApp.Data;
using RecipeManagerApp.Models;
using RecipeManagerApp.Services;

namespace RecipeManagerApp.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly RecipeManager _manager = new();
    private readonly AppSettings _settings;
    private readonly List<Recipe> _matches = new();
    private MealFilterOption _selectedMeal;
    private OptionItem _selectedLanguage;
    private OptionItem _selectedTheme;
    private OptionItem _selectedAccent;
    private double _maxCalories = 1200;
    private double _fontSize;
    private Recipe? _selectedRecipe;
    private string _statusText = string.Empty;
    private string _searchText = string.Empty;
    private int _pageIndex;
    private bool _showPhotos;

    public MainViewModel()
    {
        _settings = SettingsStore.Load();
        Loc.SetLanguage(_settings.Language);
        _fontSize = _settings.FontSize;
        _showPhotos = _settings.ShowPhotos;

        UniqueCookbook.Seed(_manager);

        MealOptions = new ObservableCollection<MealFilterOption>();
        LanguageOptions = new ObservableCollection<OptionItem>();
        ThemeOptions = new ObservableCollection<OptionItem>();
        AccentOptions = new ObservableCollection<OptionItem>();
        RebuildOptionLists();

        _selectedMeal = MealOptions[0];
        _selectedLanguage = LanguageOptions.First(item => item.Id == _settings.Language);
        _selectedTheme = ThemeOptions.FirstOrDefault(item => item.Id == _settings.Theme) ?? ThemeOptions[0];
        _selectedAccent = AccentOptions.FirstOrDefault(item => item.Id == _settings.Accent) ?? AccentOptions[0];

        IngredientFilters = new ObservableCollection<IngredientFilterItem>();
        foreach (Ingredient ingredient in _manager.GetUniqueIngredients())
        {
            IngredientFilters.Add(new IngredientFilterItem(ingredient, ApplyFilters));
        }

        FilteredRecipes = new ObservableCollection<Recipe>();
        ResetFiltersCommand = new RelayCommand(ResetFilters);
        NextPageCommand = new RelayCommand(() => ChangePage(1), () => CanGoNext);
        PrevPageCommand = new RelayCommand(() => ChangePage(-1), () => CanGoPrev);

        Loc.Changed += RefreshLanguage;
        ApplyAppearance();
        ApplyFilters();
    }

    public ObservableCollection<MealFilterOption> MealOptions { get; }
    public ObservableCollection<OptionItem> LanguageOptions { get; }
    public ObservableCollection<OptionItem> ThemeOptions { get; }
    public ObservableCollection<OptionItem> AccentOptions { get; }
    public ObservableCollection<IngredientFilterItem> IngredientFilters { get; }
    public ObservableCollection<Recipe> FilteredRecipes { get; }

    public ICommand ResetFiltersCommand { get; }
    public ICommand NextPageCommand { get; }
    public ICommand PrevPageCommand { get; }

    public int TotalRecipes => _manager.Recipes.Count;

    public MealFilterOption SelectedMeal
    {
        get => _selectedMeal;
        set
        {
            if (value is null)
            {
                return;
            }

            SetProperty(ref _selectedMeal, value);
            _pageIndex = 0;
            ApplyFilters();
        }
    }

    public OptionItem SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (value is null)
            {
                return;
            }

            SetProperty(ref _selectedLanguage, value);
            _settings.Language = value.Id;
            Loc.SetLanguage(value.Id);
            Persist();
        }
    }

    public OptionItem SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (value is null)
            {
                return;
            }

            SetProperty(ref _selectedTheme, value);
            _settings.Theme = value.Id;
            Persist();
            ApplyAppearance();
        }
    }

    public OptionItem SelectedAccent
    {
        get => _selectedAccent;
        set
        {
            if (value is null)
            {
                return;
            }

            SetProperty(ref _selectedAccent, value);
            _settings.Accent = value.Id;
            Persist();
            ApplyAppearance();
        }
    }

    public double FontSize
    {
        get => _fontSize;
        set
        {
            SetProperty(ref _fontSize, Math.Round(value));
            _settings.FontSize = _fontSize;
            Persist();
            ApplyAppearance();
        }
    }

    public bool ShowPhotos
    {
        get => _showPhotos;
        set
        {
            SetProperty(ref _showPhotos, value);
            _settings.ShowPhotos = value;
            Persist();
        }
    }

    public double MaxCalories
    {
        get => _maxCalories;
        set
        {
            SetProperty(ref _maxCalories, Math.Round(value));
            OnPropertyChanged(nameof(MaxCaloriesText));
            _pageIndex = 0;
            ApplyFilters();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            SetProperty(ref _searchText, value);
            _pageIndex = 0;
            ApplyFilters();
        }
    }

    public Recipe? SelectedRecipe
    {
        get => _selectedRecipe;
        set
        {
            SetProperty(ref _selectedRecipe, value);
            OnPropertyChanged(nameof(HasSelectedRecipe));
        }
    }

    public bool HasSelectedRecipe => SelectedRecipe is not null;
    public bool HasResults => FilteredRecipes.Count > 0;
    public bool CanGoPrev => _pageIndex > 0;
    public bool CanGoNext => (_pageIndex + 1) * _settings.PageSize < _matches.Count;

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string PageText => $"{Loc.T("Page")} {_pageIndex + 1}/{Math.Max(1, PageCount)}";

    public string MaxCaloriesText => Loc.IsEnglish
        ? $"up to {MaxCalories:0} {Loc.T("Kcal")}"
        : $"до {MaxCalories:0} {Loc.T("Kcal")}";

    public string BrandText => Loc.T("Brand");
    public string RecipesTitle => Loc.T("Recipes");
    public string MealTypeLabel => Loc.T("MealType");
    public string CaloriesLabel => Loc.T("MaxCalories");
    public string IngredientsLabel => Loc.T("Ingredients");
    public string ResetLabel => Loc.T("ResetFilters");
    public string FoundLabel => Loc.T("FoundDishes");
    public string SearchPlaceholder => Loc.T("SearchPlaceholder");
    public string EmptyLabel => Loc.T("Empty");
    public string PickLabel => Loc.T("PickCard");
    public string StepsLabel => Loc.T("Steps");
    public string AppearanceLabel => Loc.T("Appearance");
    public string LanguageLabel => Loc.T("Language");
    public string ThemeLabel => Loc.T("Theme");
    public string AccentLabel => Loc.T("Accent");
    public string FontLabel => Loc.T("FontSize");
    public string PhotosLabel => Loc.T("Photos");
    public string PrevLabel => Loc.T("Prev");
    public string NextLabel => Loc.T("Next");
    public string CatalogSizeText => Loc.IsEnglish
        ? $"{TotalRecipes} dishes in the book"
        : $"{TotalRecipes} страв у книзі";

    public string WindowTitle => Loc.T("AppTitle");

    private int PageCount => Math.Max(1, (int)Math.Ceiling(_matches.Count / (double)_settings.PageSize));

    private void ApplyFilters()
    {
        if (SelectedMeal is null)
        {
            return;
        }

        var selectedIngredients = IngredientFilters
            .Where(item => item.IsSelected)
            .Select(item => item.Key)
            .ToList();

        List<Recipe> found = _manager.FindRecipes(
            MaxCalories,
            SelectedMeal.MealType,
            selectedIngredients,
            SearchText);

        _matches.Clear();
        _matches.AddRange(found);

        if (_pageIndex >= PageCount)
        {
            _pageIndex = PageCount - 1;
        }

        FilteredRecipes.Clear();
        foreach (Recipe recipe in _matches.Skip(_pageIndex * _settings.PageSize).Take(_settings.PageSize))
        {
            FilteredRecipes.Add(recipe);
        }

        if (SelectedRecipe is not null && !_matches.Contains(SelectedRecipe))
        {
            SelectedRecipe = FilteredRecipes.FirstOrDefault();
        }
        else if (SelectedRecipe is null)
        {
            SelectedRecipe = FilteredRecipes.FirstOrDefault();
        }

        OnPropertyChanged(nameof(HasResults));
        OnPropertyChanged(nameof(PageText));
        OnPropertyChanged(nameof(CanGoPrev));
        OnPropertyChanged(nameof(CanGoNext));
        CommandManager.InvalidateRequerySuggested();

        StatusText = found.Count == 0
            ? Loc.T("Nothing")
            : (Loc.IsEnglish
                ? $"{found.Count} found · showing {FilteredRecipes.Count}"
                : $"Знайдено {found.Count} · на сторінці {FilteredRecipes.Count}");
    }

    private void ChangePage(int delta)
    {
        _pageIndex = Math.Clamp(_pageIndex + delta, 0, PageCount - 1);
        ApplyFilters();
    }

    private void ResetFilters()
    {
        _selectedMeal = MealOptions[0];
        _maxCalories = 1200;
        _searchText = string.Empty;
        _pageIndex = 0;
        OnPropertyChanged(nameof(SelectedMeal));
        OnPropertyChanged(nameof(MaxCalories));
        OnPropertyChanged(nameof(MaxCaloriesText));
        OnPropertyChanged(nameof(SearchText));

        foreach (IngredientFilterItem item in IngredientFilters)
        {
            item.IsSelected = false;
        }

        ApplyFilters();
    }

    private void RefreshLanguage()
    {
        RebuildOptionLists();
        _selectedMeal = MealOptions.FirstOrDefault(option => option.MealType == _selectedMeal.MealType) ?? MealOptions[0];
        _selectedLanguage = LanguageOptions.First(item => item.Id == _settings.Language);
        _selectedTheme = ThemeOptions.First(item => item.Id == _settings.Theme);
        _selectedAccent = AccentOptions.First(item => item.Id == _settings.Accent);

        foreach (IngredientFilterItem item in IngredientFilters)
        {
            item.RefreshName();
        }

        OnPropertyChanged(nameof(SelectedMeal));
        OnPropertyChanged(nameof(SelectedLanguage));
        OnPropertyChanged(nameof(SelectedTheme));
        OnPropertyChanged(nameof(SelectedAccent));
        OnPropertyChanged(nameof(BrandText));
        OnPropertyChanged(nameof(RecipesTitle));
        OnPropertyChanged(nameof(MealTypeLabel));
        OnPropertyChanged(nameof(CaloriesLabel));
        OnPropertyChanged(nameof(IngredientsLabel));
        OnPropertyChanged(nameof(ResetLabel));
        OnPropertyChanged(nameof(FoundLabel));
        OnPropertyChanged(nameof(SearchPlaceholder));
        OnPropertyChanged(nameof(EmptyLabel));
        OnPropertyChanged(nameof(PickLabel));
        OnPropertyChanged(nameof(StepsLabel));
        OnPropertyChanged(nameof(AppearanceLabel));
        OnPropertyChanged(nameof(LanguageLabel));
        OnPropertyChanged(nameof(ThemeLabel));
        OnPropertyChanged(nameof(AccentLabel));
        OnPropertyChanged(nameof(FontLabel));
        OnPropertyChanged(nameof(PhotosLabel));
        OnPropertyChanged(nameof(PrevLabel));
        OnPropertyChanged(nameof(NextLabel));
        OnPropertyChanged(nameof(CatalogSizeText));
        OnPropertyChanged(nameof(WindowTitle));
        OnPropertyChanged(nameof(MaxCaloriesText));
        ApplyFilters();
        SelectedRecipe = SelectedRecipe;
    }

    private void RebuildOptionLists()
    {
        MealOptions.Clear();
        MealOptions.Add(new MealFilterOption(Loc.T("AllMeals"), null));
        MealOptions.Add(new MealFilterOption(Loc.T("Breakfast"), MealType.Breakfast));
        MealOptions.Add(new MealFilterOption(Loc.T("Lunch"), MealType.Lunch));
        MealOptions.Add(new MealFilterOption(Loc.T("Dinner"), MealType.Dinner));
        MealOptions.Add(new MealFilterOption(Loc.T("Snack"), MealType.Snack));

        LanguageOptions.Clear();
        LanguageOptions.Add(new OptionItem("uk", Loc.T("LangUk")));
        LanguageOptions.Add(new OptionItem("en", Loc.T("LangEn")));

        ThemeOptions.Clear();
        ThemeOptions.Add(new OptionItem("light", Loc.T("ThemeLight")));
        ThemeOptions.Add(new OptionItem("dark", Loc.T("ThemeDark")));
        ThemeOptions.Add(new OptionItem("ocean", Loc.T("ThemeOcean")));
        ThemeOptions.Add(new OptionItem("berry", Loc.T("ThemeBerry")));
        ThemeOptions.Add(new OptionItem("contrast", Loc.T("ThemeContrast")));

        AccentOptions.Clear();
        AccentOptions.Add(new OptionItem("#C45C26", Loc.IsEnglish ? "Terracotta" : "Теракота"));
        AccentOptions.Add(new OptionItem("#1D9A8A", Loc.IsEnglish ? "Teal" : "Бірюза"));
        AccentOptions.Add(new OptionItem("#3B82F6", Loc.IsEnglish ? "Blue" : "Синій"));
        AccentOptions.Add(new OptionItem("#C43B6E", Loc.IsEnglish ? "Pink" : "Рожевий"));
        AccentOptions.Add(new OptionItem("#CA8A04", Loc.IsEnglish ? "Gold" : "Золото"));
    }

    private void ApplyAppearance()
    {
        ThemeService.Apply(_settings.Theme, _settings.Accent, _settings.FontSize);
    }

    private void Persist() => SettingsStore.Save(_settings);
}
