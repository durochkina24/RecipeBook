using RecipeBook.Models;
using RecipeBook.Storage;

namespace RecipeBook.Services;

//Главная логика приложения: хранит список рецептов, фильтрует их по времени, добавляет и удаляет рецепты, следит за сохранением в хранилище.
public class RecipeService
{
    // Зависимость от ИНТЕРФЕЙСА, а не от конкретного JSON-файла (требование задания).
    private readonly IRecipeStorage _storage;
    private readonly List<Recipe> _recipes;

    // СОБЫТИЕ: возникает каждый раз, когда список рецептов меняется (добавление или удаление). Главное окно подписано на него и обновляет интерфейс.
    // Так логика ничего не знает об окнах — слабая связанность.

    public event EventHandler RecipesChanged;

    //Все рецепты, отсортированные по времени приготовления (сверху - вниз).
    public IReadOnlyList<Recipe> Recipes => _recipes;

    public RecipeService(IRecipeStorage storage)
    {
        _storage = storage;
        _recipes = storage.Load();

        // Первый запуск: файла с рецептами еще нет - наполняем демо-данными и сохраняем.
        if (_recipes.Count == 0)
        {
            _recipes.AddRange(SeedData.CreateDemoRecipes());
            _storage.Save(_recipes);
        }

        SortByTime();
    }

  
    //Фабрика рецептов: сама решает, какой класс создать. До 15 минут включительно — QuickRecipe, дольше — FullRecipe (наследование + полиморфизм).

    public static Recipe CreateRecipe(string name, int minutes,
        List<Ingredient> ingredients, List<string> steps, string imagePath)
    {
        Recipe recipe = minutes <= QuickRecipe.MaxMinutes
            ? new QuickRecipe()
            : new FullRecipe();

        recipe.Name = name;
        recipe.CookingTimeMinutes = minutes; //свойство с проверкой (инкапсуляция)
        recipe.ImagePath = imagePath;
        recipe.Ingredients = ingredients;
        recipe.Steps = steps;
        return recipe;
    }

    // Рецепты, которые укладываются в заданное время. Список уже отсортирован по возрастанию минут — сверху самые быстрые.
    public List<Recipe> GetByMaxTime(int maxMinutes)
        => _recipes
            .Where(r => r.CookingTimeMinutes <= maxMinutes)
            .OrderBy(r => r.CookingTimeMinutes)
            .ToList();

    //Добавляет рецепт, сохраняет файл и уведомляет интерфейс.
    public void Add(Recipe recipe)
    {
        _recipes.Add(recipe);
        SortByTime();
        _storage.Save(_recipes);                       // автосохранение в JSON
        RecipesChanged?.Invoke(this, EventArgs.Empty);  // событие для интерфейса
    }

    //Удаляет рецепт, сохраняет файл и уведомляет интерфейс.
    public void Remove(Recipe recipe)
    {
        _recipes.Remove(recipe);
        _storage.Save(_recipes);
        RecipesChanged?.Invoke(this, EventArgs.Empty);
    }
    //Заменяет рецепт обновлённой версией (после редактирования). Объект пересоздаётся целиком: если новое время перешло границу 15 минут,
    //фабрика CreateRecipe создаст уже другой класс — QuickRecipe или FullRecipe.
    public void Replace(Recipe oldRecipe, Recipe newRecipe)
    {
        int index = _recipes.IndexOf(oldRecipe);
        if (index < 0)
            return;

        _recipes[index] = newRecipe;
        SortByTime();
        _storage.Save(_recipes);
        RecipesChanged?.Invoke(this, EventArgs.Empty);
    }

    private void SortByTime()
        => _recipes.Sort((a, b) => a.CookingTimeMinutes.CompareTo(b.CookingTimeMinutes));
}
