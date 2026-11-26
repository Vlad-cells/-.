using RecipeManagerApp.Models;
using RecipeManagerApp.Services;

namespace RecipeManagerApp.Data;

/// <summary>
/// 15 різних страв. Кожна має власне фото саме цієї страви.
/// </summary>
public static class UniqueCookbook
{
    public static void Seed(RecipeManager manager)
    {
        var p = Pantry.Create();

        Add(manager, p, "Вівсянка з бананом", "Banana oatmeal", MealType.Breakfast, 15, 1, "oats:60,milk:200,banana:100,honey:15",
            "Залийте вівсянку молоком.|Варіть 8 хвилин.|Додайте банан і мед.",
            "Pour milk over oats.|Cook 8 minutes.|Add banana and honey.");
        Add(manager, p, "Омлет із сиром і помідором", "Cheese tomato omelette", MealType.Breakfast, 12, 1, "egg:120,cheese:40,tomato:80,oil:5",
            "Збийте яйця.|Вилийте на сковорідку.|Додайте сир і помідор, складіть навпіл.",
            "Beat eggs.|Pour into the pan.|Add cheese and tomato, fold.");
        Add(manager, p, "Млинці з ягодами", "Berry pancakes", MealType.Breakfast, 25, 2, "flour:80,milk:180,egg:50,berries:80,honey:20",
            "Замісіть тісто.|Смажте млинці.|Подавайте з ягодами і медом.",
            "Make the batter.|Fry pancakes.|Serve with berries and honey.");
        Add(manager, p, "Сирники зі сметаною", "Syrnyky with sour cream", MealType.Breakfast, 25, 2, "cottage:200,egg:50,flour:40,honey:20",
            "Змішайте сир, яйце і борошно.|Сформуйте кружальця.|Смажте 4 хвилини з боку.",
            "Mix cottage cheese, egg and flour.|Shape rounds.|Fry 4 minutes per side.");
        Add(manager, p, "Тост з авокадо", "Avocado toast", MealType.Breakfast, 8, 1, "bread:40,avocado:80,egg:50,tomato:40",
            "Підсмажте хліб.|Розімніть авокадо.|Викладіть яйце і помідор.",
            "Toast the bread.|Mash avocado.|Top with egg and tomato.");
        Add(manager, p, "Шакшука", "Shakshuka", MealType.Breakfast, 20, 2, "egg:120,tomato:200,pepper:80,onion:50,oil:8",
            "Тушкуйте цибулю, перець і помідор.|Зробіть лунки і вбийте яйця.|Накрийте на 5 хвилин.",
            "Stew onion, pepper and tomato.|Make wells and add eggs.|Cover for 5 minutes.");

        Add(manager, p, "Борщ український", "Ukrainian borscht", MealType.Lunch, 90, 4, "beet:150,cabbage:120,carrot:80,potato:150,beef:120,tomato:80",
            "Зваріть бульйон з яловичини.|Додайте буряк, капусту, картоплю і моркву.|Варіть 40 хвилин, заправте томатом.",
            "Simmer beef stock.|Add beet, cabbage, potato and carrot.|Cook 40 minutes, finish with tomato.");
        Add(manager, p, "Курка з рисом і броколі", "Chicken rice broccoli", MealType.Lunch, 30, 1, "chicken:150,rice:180,broccoli:120,oil:10",
            "Відваріть рис.|Обсмажте курку.|Бланшуйте броколі і змішайте.",
            "Boil rice.|Sear chicken.|Blanch broccoli and toss together.");
        Add(manager, p, "Грецький салат", "Greek salad", MealType.Lunch, 12, 2, "tomato:150,cucumber:100,cheese:60,olive:30,oil:10",
            "Наріжте овочі.|Додайте сир і оливки.|Заправте олією.",
            "Chop vegetables.|Add cheese and olives.|Dress with oil.");
        Add(manager, p, "Паста карбонара", "Pasta carbonara", MealType.Lunch, 20, 1, "pasta:100,egg:50,cheese:40,bacon:50",
            "Відваріть пасту.|Обсмажте бекон.|Змішайте з яйцем і сиром без кип’ятіння.",
            "Boil pasta.|Fry bacon.|Toss with egg and cheese off the heat.");
        Add(manager, p, "Рамен з яйцем", "Egg ramen", MealType.Lunch, 25, 1, "pasta:90,egg:50,soy:15,spinach:50,mushroom:50",
            "Зваріть локшину.|Зробіть бульйон із соєю.|Додайте яйце, шпинат і гриби.",
            "Cook noodles.|Make soy broth.|Add egg, spinach and mushrooms.");
        Add(manager, p, "Суші-боул", "Sushi bowl", MealType.Lunch, 20, 1, "rice:150,salmon:90,cucumber:60,avocado:60,soy:10",
            "Відваріть рис.|Наріжте лосось, огірок і авокадо.|Викладіть у піалу і полийте соусом.",
            "Cook the rice.|Slice salmon, cucumber and avocado.|Arrange in a bowl and drizzle sauce.");

        Add(manager, p, "Лазанья", "Lasagna", MealType.Dinner, 70, 4, "pasta:120,beef:160,tomato:180,cheese:80,milk:100",
            "Обсмажте фарш із томатом.|Перешаруйте з пастою і сиром.|Запікайте 40 хвилин при 180°C.",
            "Brown the beef with tomato.|Layer with pasta and cheese.|Bake 40 minutes at 180°C.");
        Add(manager, p, "Бургер домашній", "Homemade burger", MealType.Dinner, 25, 1, "beef:150,bread:80,tomato:40,lettuce:20,cheese:20",
            "Сформуйте і обсмажте котлету.|Підсмажте булочку.|Зберіть з сиром, помідором і салатом.",
            "Shape and sear the patty.|Toast the bun.|Assemble with cheese, tomato and lettuce.");
        Add(manager, p, "Лосось із картоплею", "Salmon with potatoes", MealType.Dinner, 30, 1, "salmon:180,potato:200,yogurt:50,garlic:5",
            "Запечіть картоплю.|Обсмажте або запечіть лосось.|Подайте з часниковим йогуртом.",
            "Roast the potatoes.|Sear or bake the salmon.|Serve with garlic yogurt.");
    }

    private static void Add(
        RecipeManager manager,
        Dictionary<string, Ingredient> pantry,
        string nameUk,
        string nameEn,
        MealType meal,
        int minutes,
        int servings,
        string ingredients,
        string stepsUk,
        string stepsEn)
    {
        var recipe = new Recipe(nameUk, meal, ImagePath(nameEn), minutes, servings, nameEn);
        foreach (string part in ingredients.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] pair = part.Split(':');
            recipe.AddIngredient(pantry[pair[0].Trim()], double.Parse(pair[1], System.Globalization.CultureInfo.InvariantCulture));
        }

        string[] uk = stepsUk.Split('|');
        string[] en = stepsEn.Split('|');
        for (int i = 0; i < uk.Length; i++)
        {
            recipe.AddInstructionStep(uk[i], i < en.Length ? en[i] : uk[i]);
        }

        manager.AddRecipe(recipe);
    }

    internal static string ImageFileName(string nameEn)
    {
        var chars = nameEn.ToLowerInvariant().Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray();
        string slug = new string(chars);
        while (slug.Contains("--"))
        {
            slug = slug.Replace("--", "-");
        }

        return slug.Trim('-') + ".jpg";
    }

    private static string ImagePath(string nameEn) => "Assets/Images/" + ImageFileName(nameEn);
}
