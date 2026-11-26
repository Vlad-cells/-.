namespace RecipeManagerApp.Models;

/// <summary>
/// Один крок приготування зі порядковим номером для відображення в UI.
/// </summary>
public sealed class RecipeStep
{
    public RecipeStep(int number, string text)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Текст кроку не може бути порожнім.", nameof(text));
        }

        Number = number;
        Text = text.Trim();
    }

    public int Number { get; }

    public string Text { get; }

    public string NumberText => Number.ToString();

    public override string ToString() => $"{Number}. {Text}";
}
