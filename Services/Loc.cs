namespace RecipeManagerApp.Services;

public static class Loc
{
    public static event Action? Changed;

    public static string Language { get; private set; } = "uk";

    public static bool IsEnglish => Language == "en";

    public static void SetLanguage(string language)
    {
        string value = language == "en" ? "en" : "uk";
        if (Language == value)
        {
            return;
        }

        Language = value;
        Changed?.Invoke();
    }

    public static string T(string key)
    {
        if (Language == "en" && English.TryGetValue(key, out string? en))
        {
            return en;
        }

        return Ukrainian.TryGetValue(key, out string? uk) ? uk : key;
    }

    private static readonly Dictionary<string, string> Ukrainian = new()
    {
        ["AppTitle"] = "Кулінарна книга",
        ["Brand"] = "КУЛІНАРНА КНИГА",
        ["Recipes"] = "Рецепти",
        ["MealType"] = "Прийом їжі",
        ["MaxCalories"] = "Максимум калорій",
        ["Ingredients"] = "Інгредієнти",
        ["ResetFilters"] = "Скинути фільтри",
        ["FoundDishes"] = "Знайдені страви",
        ["SearchPlaceholder"] = "Пошук за назвою...",
        ["Empty"] = "Немає рецептів за цими фільтрами",
        ["PickCard"] = "Оберіть картку рецепта",
        ["Steps"] = "Покрокова інструкція",
        ["Appearance"] = "Вигляд",
        ["Language"] = "Мова",
        ["Theme"] = "Тема",
        ["Accent"] = "Акцент",
        ["FontSize"] = "Розмір шрифту",
        ["Photos"] = "Фото страв",
        ["Page"] = "Сторінка",
        ["AllMeals"] = "Усі прийоми їжі",
        ["Breakfast"] = "Сніданок",
        ["Lunch"] = "Обід",
        ["Dinner"] = "Вечеря",
        ["Snack"] = "Перекус",
        ["Kcal"] = "ккал",
        ["Min"] = "хв",
        ["Gram"] = "г",
        ["ThemeLight"] = "Папір",
        ["ThemeDark"] = "Ніч",
        ["ThemeOcean"] = "Океан",
        ["ThemeBerry"] = "Ягода",
        ["ThemeContrast"] = "Контраст",
        ["LangUk"] = "Українська",
        ["LangEn"] = "English",
        ["Nothing"] = "Нічого не знайдено. Послабте фільтри.",
        ["Prev"] = "Назад",
        ["Next"] = "Далі"
    };

    private static readonly Dictionary<string, string> English = new()
    {
        ["AppTitle"] = "Cookbook",
        ["Brand"] = "COOKBOOK",
        ["Recipes"] = "Recipes",
        ["MealType"] = "Meal",
        ["MaxCalories"] = "Max calories",
        ["Ingredients"] = "Ingredients",
        ["ResetFilters"] = "Reset filters",
        ["FoundDishes"] = "Matching dishes",
        ["SearchPlaceholder"] = "Search by name...",
        ["Empty"] = "No recipes match these filters",
        ["PickCard"] = "Select a recipe card",
        ["Steps"] = "Step-by-step method",
        ["Appearance"] = "Appearance",
        ["Language"] = "Language",
        ["Theme"] = "Theme",
        ["Accent"] = "Accent",
        ["FontSize"] = "Font size",
        ["Photos"] = "Dish photos",
        ["Page"] = "Page",
        ["AllMeals"] = "All meals",
        ["Breakfast"] = "Breakfast",
        ["Lunch"] = "Lunch",
        ["Dinner"] = "Dinner",
        ["Snack"] = "Snack",
        ["Kcal"] = "kcal",
        ["Min"] = "min",
        ["Gram"] = "g",
        ["ThemeLight"] = "Paper",
        ["ThemeDark"] = "Night",
        ["ThemeOcean"] = "Ocean",
        ["ThemeBerry"] = "Berry",
        ["ThemeContrast"] = "Contrast",
        ["LangUk"] = "Українська",
        ["LangEn"] = "English",
        ["Nothing"] = "Nothing found. Loosen the filters.",
        ["Prev"] = "Back",
        ["Next"] = "Next"
    };
}
