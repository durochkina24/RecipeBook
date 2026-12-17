using RecipeBook.Helpers;

namespace RecipeBook.Models;

/// Быстрый рецепт — блюдо, которое готовится не дольше 15 минут, НАСЛЕДОВАНИЕ: получает всё общее от класса Recipe.
public class QuickRecipe : Recipe
{
    //Граница «быстрых» рецептов в минутах.
    public const int MaxMinutes = 15;

    //ПОЛИМОРФИЗМ: своё описание с пометкой «Быстро».
    public override string GetSummary() => $"⚡ Быстро: всего {TimeFormatter.Format(CookingTimeMinutes)} — можно готовить прямо сейчас.";

    public override string TypeLabel => "⚡ Быстрый";
}
