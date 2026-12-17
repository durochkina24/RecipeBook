using RecipeBook.Models;

namespace RecipeBook.Storage;

// ИНТЕРФЕЙС хранилища рецептов.
//Сервис работает именно с ним, а не с конкретным файлом: сегодня данные лежат в JSON,
//а завтра IRecipeStorage может реализовать, например, база данных — и логике приложения не понадобится ни одной правки.

public interface IRecipeStorage
{
    //Загружает все рецепты из хранилища.
    List<Recipe> Load();

    //Сохраняет все рецепты в хранилище.
    void Save(List<Recipe> recipes);
}
