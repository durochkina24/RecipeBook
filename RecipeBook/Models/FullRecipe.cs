using RecipeBook.Helpers;

namespace RecipeBook.Models;

//Полный рецепт — блюдо, требующее спокойного приготовления (дольше 15 минут), НАСЛЕДОВАНИЕ: получает всё общее от класса Recipe.
public class FullRecipe : Recipe
{
    //ПОЛИМОРФИЗМ: своё описание для «длинных» рецептов.
    public override string GetSummary() => $"Полный рецепт: {TimeFormatter.Format(CookingTimeMinutes)} — рассчитайте время заранее.";

    public override string TypeLabel => "Полный рецепт";
}
