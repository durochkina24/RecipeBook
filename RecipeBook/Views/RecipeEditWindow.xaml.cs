using System.IO;
using System.Windows;
using RecipeBook.Helpers;
using RecipeBook.Models;

namespace RecipeBook.Views;

/// <summary>
/// Диалоговое окно добавления нового рецепта.
/// Проверяет введённые данные и передаёт их главному окну.
/// </summary>
public partial class RecipeEditWindow : Window
{
    // относительный путь к копии выбранного фото внутри папки программы
    private string _selectedImagePath = string.Empty;

    // данные, которые заберёт главное окно после нажатия «Сохранить»
    public string RecipeName { get; private set; } = string.Empty;
    public int Minutes { get; private set; }
    public List<Ingredient> Ingredients { get; private set; } = new();
    public List<string> Steps { get; private set; } = new();
    public string ImagePath => _selectedImagePath;

    public RecipeEditWindow()
    {
        InitializeComponent();
        PreviewImage.Source = ImageHelper.LoadImage(null); // заглушка «нет фото»
    }

    /// <summary>
    /// Режим редактирования: окно открыто с данными существующего рецепта.
    /// </summary>
    public RecipeEditWindow(Recipe recipe)
        : this()
    {
        Title = "Редактирование рецепта";
        HeaderText.Text = "Редактирование рецепта";
        SubtitleText.Text = "измените поля — правки сразу сохранятся";
        SaveButton.Content = "Сохранить изменения";

        // заполняем поля текущими данными рецепта
        NameBox.Text = recipe.Name;
        MinutesBox.Text = recipe.CookingTimeMinutes.ToString();
        IngredientsBox.Text = string.Join(Environment.NewLine, recipe.Ingredients); // «Яйца — 3 шт»
        StepsBox.Text = string.Join(Environment.NewLine, recipe.Steps);

        // существующее фото остаётся, пока пользователь не выберет новое
        _selectedImagePath = recipe.ImagePath;
        PreviewImage.Source = ImageHelper.LoadImage(recipe.ImagePath);
        if (!string.IsNullOrWhiteSpace(recipe.ImagePath))
            PreviewHint.Visibility = Visibility.Collapsed;
    }

    /// <summary>Выбор фото блюда: копируем картинку в папку Images рядом с программой.</summary>
    private void OnPickPhoto(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Выберите фотографию блюда",
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
        };

        if (dialog.ShowDialog() != true)
            return;

        // копия в папке Images, чтобы рецепт не «потерял» фото,
        // даже если исходный файл переедет или удалится
        string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        Directory.CreateDirectory(imagesFolder);

        string fileName = $"user_{Guid.NewGuid():N}{Path.GetExtension(dialog.FileName).ToLowerInvariant()}";
        File.Copy(dialog.FileName, Path.Combine(imagesFolder, fileName), overwrite: true);

        _selectedImagePath = $"Images/{fileName}";
        PreviewImage.Source = ImageHelper.LoadImage(_selectedImagePath);
        PreviewHint.Visibility = Visibility.Collapsed;
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        // --- проверяем введённые данные ---
        string name = NameBox.Text.Trim();
        if (name.Length == 0)
        {
            ShowError("Введите название блюда.");
            return;
        }

        if (!int.TryParse(MinutesBox.Text.Trim(), out int minutes))
        {
            ShowError("Время приготовления должно быть целым числом (в минутах).");
            return;
        }

        if (minutes < Recipe.MinCookingTime)
        {
            ShowError($"Время приготовления — не меньше {Recipe.MinCookingTime} минуты.");
            return;
        }

        Ingredients = ParseIngredients(IngredientsBox.Text);
        if (Ingredients.Count == 0)
        {
            ShowError("Добавьте хотя бы один ингредиент.");
            return;
        }

        Steps = ParseSteps(StepsBox.Text);
        if (Steps.Count == 0)
        {
            ShowError("Опишите хотя бы один шаг приготовления.");
            return;
        }

        RecipeName = name;
        Minutes = minutes;

        DialogResult = true; // закрывает окно: «главное окно, можно сохранять»
    }

    private void OnCancel(object sender, RoutedEventArgs e)
        => DialogResult = false;

    /// <summary>
    /// Разбирает строки вида «Яйца — 3 шт» в ингредиенты.
    /// Если тире нет — вся строка считается названием продукта.
    /// </summary>
    private static List<Ingredient> ParseIngredients(string text)
    {
        var result = new List<Ingredient>();

        foreach (string rawLine in text.Split('\n'))
        {
            string line = rawLine.Trim().TrimEnd('\r');
            if (line.Length == 0)
                continue;

            int dash = line.IndexOfAny(new[] { '—', '-' });
            if (dash > 0)
                result.Add(new Ingredient(line[..dash].Trim(), line[(dash + 1)..].Trim()));
            else
                result.Add(new Ingredient(line, string.Empty));
        }

        return result;
    }

    /// <summary>Разбирает текст на шаги: одна строка — один шаг.</summary>
    private static List<string> ParseSteps(string text)
        => text.Split('\n')
            .Select(line => line.Trim().TrimEnd('\r'))
            .Where(line => line.Length > 0)
            .ToList();

    private void ShowError(string message)
    {
        ErrorText.Text = "❗ " + message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
