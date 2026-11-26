using RecipeManagerApp.Models;
using RecipeManagerApp.Services;

namespace RecipeManagerApp.Data;

/// <summary>
/// Базовий каталог страв у коді. Додаткові рецепти підвантажуються з JSON.
/// </summary>
public static class SampleCatalog
{
    public static void Seed(RecipeManager manager)
    {
        var oats = new Ingredient("Вівсянка", 379);
        var milk = new Ingredient("Молоко", 64);
        var banana = new Ingredient("Банан", 89);
        var honey = new Ingredient("Мед", 304);
        var egg = new Ingredient("Яйце", 155);
        var cheese = new Ingredient("Сир", 350);
        var tomato = new Ingredient("Помідор", 18);
        var chicken = new Ingredient("Куряче філе", 165);
        var rice = new Ingredient("Рис", 130);
        var broccoli = new Ingredient("Броколі", 34);
        var oliveOil = new Ingredient("Оливкова олія", 884);
        var salmon = new Ingredient("Лосось", 208);
        var potato = new Ingredient("Картопля", 77);
        var yogurt = new Ingredient("Йогурт", 59);
        var cucumber = new Ingredient("Огірок", 15);
        var lettuce = new Ingredient("Салат", 15);
        var carrot = new Ingredient("Морква", 41);
        var flour = new Ingredient("Борошно", 364);
        var berries = new Ingredient("Ягоди", 57);
        var lentils = new Ingredient("Сочевиця", 116);
        var garlic = new Ingredient("Часник", 149);
        var pasta = new Ingredient("Паста", 131);
        var avocado = new Ingredient("Авокадо", 160);
        var bread = new Ingredient("Хліб", 265);
        var buckwheat = new Ingredient("Гречка", 110);
        var mushroom = new Ingredient("Гриби", 22);
        var onion = new Ingredient("Цибуля", 40);

        Add(
            manager,
            "Вівсянка з бананом",
            MealType.Breakfast,
            "Assets/Images/oatmeal.jpg",
            15,
            1,
            ingredients: new (Ingredient, double)[] { (oats, 60), (milk, 200), (banana, 100), (honey, 15) },
            steps:
            [
                "Всипте вівсянку в сотейник і залийте холодним молоком, щоб крупа рівномірно набухла.",
                "Поставте на середній вогонь і варіть 7–8 хвилин, помішуючи, до кремової консистенції.",
                "Зніміть з вогню, додайте нарізаний банан і мед. Перемішайте і дайте постояти 1 хвилину."
            ]);

        Add(
            manager,
            "Омлет із сиром і помідором",
            MealType.Breakfast,
            "Assets/Images/omelette.jpg",
            12,
            1,
            [(egg, 120), (cheese, 40), (tomato, 80), (oliveOil, 5)],
            [
                "Розбийте яйця у миску, злегка підсоліть і збийте виделкою до однорідності — не до піни.",
                "Розігрійте сковорідку з оливковою олією на середньому вогні.",
                "Вилийте яйця, розподіліть сир і тонкі скибки помідора. Накрийте кришкою на 2–3 хвилини.",
                "Складіть омлет навпіл лопаткою і зніміть, поки середина ще м’яка."
            ]);

        Add(
            manager,
            "Млинці з ягодами",
            MealType.Breakfast,
            "Assets/Images/pancakes.jpg",
            25,
            2,
            [(flour, 80), (milk, 180), (egg, 50), (berries, 80), (honey, 20)],
            [
                "Змішайте борошно з яйцем, потім поступово влийте молоко, щоб не було грудочок.",
                "Дайте тісту постояти 10 хвилин — клейковина розслабиться, млинці будуть еластичнішими.",
                "Смажте тонкі млинці на середньому вогні по 1–1,5 хвилини з кожного боку.",
                "Подавайте з ягодами та медом одразу, поки млинці теплі."
            ]);

        Add(
            manager,
            "Курка з рисом і броколі",
            MealType.Lunch,
            "Assets/Images/chicken.jpg",
            30,
            1,
            [(chicken, 150), (rice, 180), (broccoli, 120), (oliveOil, 10)],
            [
                "Промийте рис до прозорої води і відваріть у підсоленій воді 12–14 хвилин.",
                "Куряче філе наріжте смужками й обсушіть — так воно краще підрум’яниться.",
                "Обсмажте курку на олії 6–7 хвилин до золотистої скоринки.",
                "Броколі бланшуйте 3–4 хвилини, змішайте з рисом і куркою, підсоліть за смаком."
            ]);

        Add(
            manager,
            "Сочевичний суп",
            MealType.Lunch,
            "Assets/Images/soup.jpg",
            35,
            2,
            [(lentils, 80), (carrot, 100), (tomato, 120), (oliveOil, 8), (garlic, 8)],
            [
                "Моркву натріть, помідор дрібно наріжте, часник роздавіть ножем.",
                "На олії 3–4 хвилини підсмажте овочі, доки не з’явиться солодкий аромат.",
                "Додайте промиту сочевицю і 600 мл води. Доведіть до кипіння і зніміть піну.",
                "Варіть на малому вогні 25 хвилин, доки сочевиця не стане м’якою."
            ]);

        Add(
            manager,
            "Овочевий салат з куркою",
            MealType.Lunch,
            "Assets/Images/salad.jpg",
            20,
            1,
            [(chicken, 100), (lettuce, 80), (cucumber, 80), (tomato, 90), (oliveOil, 8)],
            [
                "Запечіть або відваріть куряче філе до готовності й дайте охолонути.",
                "Салат порвіть руками, огірок і помідор наріжте середнім кубиком.",
                "Курку наріжте смужками, змішайте з овочами і заправте олією перед подачею."
            ]);

        Add(
            manager,
            "Лосось із картоплею",
            MealType.Dinner,
            "Assets/Images/salmon.jpg",
            30,
            1,
            [(salmon, 180), (potato, 200), (yogurt, 50), (garlic, 5)],
            [
                "Духовку розігрійте до 180°C. Картоплю наріжте часточками і викладіть на пергамент.",
                "Стейк лосося обсушіть, злегка посоліть і покладіть поряд із картоплею.",
                "Запікайте 18–20 хвилин: риба має лишатися вологою всередині.",
                "Йогурт змішайте з розчавленим часником і подайте як холодний соус."
            ]);

        Add(
            manager,
            "Йогурт з бананом",
            MealType.Dinner,
            "Assets/Images/yogurt.jpg",
            5,
            1,
            [(yogurt, 200), (banana, 80)],
            [
                "Банан наріжте кружальцями товщиною близько 5 мм.",
                "Викладіть йогурт у піалу, зверху — банан. За бажанням додайте ложку меду."
            ]);

        Add(
            manager,
            "Паста з помідорами",
            MealType.Lunch,
            "Assets/Images/pasta.jpg",
            20,
            1,
            [(pasta, 100), (tomato, 150), (garlic, 8), (oliveOil, 10), (cheese, 20)],
            [
                "Відваріть пасту в підсоленій воді на 1 хвилину менше, ніж на пакуванні.",
                "На олії 30 секунд прогрійте часник, додайте помідори і тушкуйте 6–7 хвилин.",
                "Перекладіть пасту в сковорідку з 2 ложками води від варіння і перемішайте.",
                "Зніміть з вогню, посипте сиром і одразу подавайте."
            ]);

        Add(
            manager,
            "Тост з авокадо",
            MealType.Breakfast,
            "Assets/Images/avocado.jpg",
            8,
            1,
            [(bread, 40), (avocado, 80), (egg, 50), (tomato, 40)],
            [
                "Підсмажте хліб на сухій сковорідці або в тостері до хрусткої скоринки.",
                "Авокадо розімніть виделкою з дрібкою солі і намастіть на тост.",
                "Зверху викладіть яйце і кілька скибок помідора."
            ]);

        Add(
            manager,
            "Гречка з грибами",
            MealType.Dinner,
            "Assets/Images/buckwheat.jpg",
            25,
            1,
            [(buckwheat, 80), (mushroom, 120), (onion, 50), (oliveOil, 8)],
            [
                "Промийте гречку і відваріть у співвідношенні 1:2 з водою 12–15 хвилин під кришкою.",
                "Цибулю і гриби наріжте, обсмажте на олії 8–10 хвилин до золотистого кольору.",
                "Змішайте гречку з грибами, підсоліть і дайте настоятися 2 хвилини під кришкою."
            ]);
    }

    private static void Add(
        RecipeManager manager,
        string name,
        MealType mealType,
        string imagePath,
        int minutes,
        int servings,
        (Ingredient Ingredient, double Grams)[] ingredients,
        string[] steps)
    {
        var recipe = new Recipe(name, mealType, imagePath, minutes, servings);
        foreach ((Ingredient ingredient, double grams) in ingredients)
        {
            recipe.AddIngredient(ingredient, grams);
        }

        foreach (string step in steps)
        {
            recipe.AddInstructionStep(step);
        }

        manager.AddRecipe(recipe);
    }
}
