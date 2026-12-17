namespace RecipeBook.Models;

//Ингредиент рецепта: название продукта и его количество.
public class Ingredient
{
    //Название продукта, например «Яйца».
    public string Name { get; set; } = string.Empty;

    //Количество продукта, например «3 шт».
    public string Amount { get; set; } = string.Empty;

    public Ingredient()
    {
    }

    public Ingredient(string name, string amount)
    {
        Name = name;
        Amount = amount;
    }

    //Строка вида «Яйца — 3 шт» для отображения в интерфейсе.
    public override string ToString() => string.IsNullOrWhiteSpace(Amount) ? Name : $"{Name} — {Amount}";
}
