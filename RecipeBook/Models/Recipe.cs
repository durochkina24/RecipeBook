using System.Text.Json.Serialization;
using RecipeBook.Helpers;

namespace RecipeBook.Models;

//Базовый класс рецепта. Хранит всё общее, что есть у любого блюда: название, время приготовления, фото, ингредиенты и шаги.

//НАСЛЕДОВАНИЕ: от Recipe наследуются QuickRecipe (до 15 минут) и FullRecipe.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "тип")]
[JsonDerivedType(typeof(QuickRecipe), "быстрый")]
[JsonDerivedType(typeof(FullRecipe), "полный")]
public abstract class Recipe
{
    //Минимально допустимое время приготовления (в минутах).
    public const int MinCookingTime = 1;

    // ИНКАПСУЛЯЦИЯ: поле скрыто (private), доступ к нему — только через свойство ниже.
    private int _cookingTimeMinutes;

    //Название блюда.
    public string Name { get; set; } = string.Empty;


    //Путь к фотографии блюда: относительный или полный. Если файла нет — интерфейс покажет картинку-заглушку.
    public string ImagePath { get; set; } = string.Empty;

    //Необходимые продукты.
    public List<Ingredient> Ingredients { get; set; } = new();

    //Шаги приготовления в порядке выполнения.
    public List<string> Steps { get; set; } = new();

  
    /// ИНКАПСУЛЯЦИЯ: время приготовления доступно через свойство с проверкой. Но значение меньше одной минуты не допускается.
   
    public int CookingTimeMinutes
    {
        get => _cookingTimeMinutes;
        set
        {
            if (value < MinCookingTime)
                throw new ArgumentOutOfRangeException(nameof(value),
                    $"Время приготовления не может быть меньше {MinCookingTime} минуты.");

            _cookingTimeMinutes = value;
        }
    }

    //Пометка о виде рецепта для цветного бейджа в карточке.
    public virtual string TypeLabel => "Рецепт";

    //Время в короткой форме для бейджа: «45 мин», «1 ч 30 мин».
    [JsonIgnore]
    public string TimeText => TimeFormatter.FormatShort(CookingTimeMinutes);

    //Свойство для привязки в XAML — вызывает виртуальный метод GetSummary().
    [JsonIgnore]
    public string Summary => GetSummary();

    ///ПОЛИМОРФИЗМ: краткое описание рецепта. Классы-наследники переопределяют метод и добавляют свою специфику (например, «Быстро»).
    public virtual string GetSummary() => $"Время приготовления: {TimeFormatter.Format(CookingTimeMinutes)}.";
}
