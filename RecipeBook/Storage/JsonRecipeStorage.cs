using System.IO;
using System.Text.Json;
using RecipeBook.Models;

namespace RecipeBook.Storage;

//Хранилище рецептов в JSON-файле (встроенная библиотека System.Text.Json).
//Реализует интерфейс IRecipeStorage — поэтому остальное приложение не знает, что данные физически лежат в файле.

public class JsonRecipeStorage : IRecipeStorage
{
    //Настройки сериализации: отступы, чтобы файл можно было открыть и почитать.
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _filePath;

    public JsonRecipeStorage(string filePath)
    {
        _filePath = filePath;
    }

    public List<Recipe> Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new List<Recipe>(); //файла ещё нет — вернём пустой список

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Recipe>>(json, Options) ?? new List<Recipe>();
        }
        catch
        {
            //Файл повреждён или занят — работаем с пустым списком. При первом сохранении он будет перезаписан корректным JSON.
            return new List<Recipe>();
        }
    }

    public void Save(List<Recipe> recipes)
    {
        //на всякий случай создаём папку для файла
        string folder = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        string json = JsonSerializer.Serialize(recipes, Options);
        File.WriteAllText(_filePath, json);
    }
}
