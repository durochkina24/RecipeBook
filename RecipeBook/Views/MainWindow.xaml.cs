using System.IO;
using System.Windows;
using System.Windows.Controls;
using RecipeBook.Helpers;
using RecipeBook.Models;
using RecipeBook.Services;
using RecipeBook.Storage;

namespace RecipeBook.Views;

/// <summary>
/// Главное окно приложения: список рецептов слева, карточка выбранного
/// рецепта справа, фильтр по времени приготовления сверху.
/// </summary>
public partial class MainWindow : Window
{
    private readonly RecipeService _recipeService;

    public MainWindow()
    {
        InitializeComponent();

        // ХРАНИЛИЩЕ: JSON-файл рядом с программой. Сервис работает с интерфейсом
        // IRecipeStorage — его можно заменить на базу данных, не трогая логику.
        string dataFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "recipes.json");
        IRecipeStorage storage = new JsonRecipeStorage(dataFile);
        _recipeService = new RecipeService(storage);

        // СОБЫТИЕ: окно подписывается на изменения списка рецептов.
        // Когда сервис добавляет или удаляет рецепт, он вызывает RecipesChanged,
        // и окно само обновляет интерфейс (loose coupling).
        _recipeService.RecipesChanged += OnRecipesChanged;

        // Ползунок времени: при запуске показываем все рецепты.
        TimeSlider.ValueChanged += OnTimeFilterChanged;
        TimeSlider.Value = TimeSlider.Maximum; // вызовет обновление списка
    }

    // ================= СПИСОК И ФИЛЬТР =================

    /// <summary>Обновляет список с учётом фильтра по времени.</summary>
    private void RefreshList()
    {
        int maxMinutes = (int)TimeSlider.Value;

        // Ползунок в крайнем правом положении означает «240 минут и более»:
        // показываем все рецепты без ограничения по времени.
        bool showAll = maxMinutes >= TimeSlider.Maximum;
        List<Recipe> shown = showAll
            ? _recipeService.Recipes.ToList()
            : _recipeService.GetByMaxTime(maxMinutes);

        Recipe current = RecipeList.SelectedItem as Recipe;
        RecipeList.ItemsSource = shown;

        // сохраняем текущий выбор, если рецепт остался в отфильтрованном списке
        Recipe toSelect = shown.Contains(current) ? current : shown.FirstOrDefault();
        RecipeList.SelectedItem = toSelect; // вызовет SelectionChanged → обновится карточка

        // надпись: «до 1 часа 30 минут», «4 часа и более»
        TimeValueText.Text = showAll
            ? $"{TimeFormatter.Format((int)TimeSlider.Maximum)} и более"
            : $"до {TimeFormatter.FormatAfter(maxMinutes)}";
        ResetFilterButton.IsEnabled = !showAll;
        CountText.Text = showAll
            ? $"всего рецептов: {_recipeService.Recipes.Count}"
            : $"показано {shown.Count} из {_recipeService.Recipes.Count}";
    }

    private void OnRecipesChanged(object sender, EventArgs e)
        => RefreshList();

    private void OnTimeFilterChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        => RefreshList();

    private void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
        => UpdateDetails(RecipeList.SelectedItem as Recipe);

    private void OnResetFilter(object sender, RoutedEventArgs e)
        => TimeSlider.Value = TimeSlider.Maximum; // вызовет OnTimeFilterChanged

    // ================= ДОБАВЛЕНИЕ И УДАЛЕНИЕ =================

    private void OnAddRecipe(object sender, RoutedEventArgs e)
    {
        var dialog = new RecipeEditWindow { Owner = this };

        if (dialog.ShowDialog() == true)
        {
            // Фабрика рецептов сама выбирает класс:
            // до 15 минут — QuickRecipe, дольше — FullRecipe.
            Recipe recipe = RecipeService.CreateRecipe(
                dialog.RecipeName, dialog.Minutes, dialog.Ingredients, dialog.Steps, dialog.ImagePath);

            _recipeService.Add(recipe); // сохранит JSON и вызовет событие RecipesChanged

            // показываем только что добавленный рецепт
            RecipeList.SelectedItem = recipe;
            RecipeList.ScrollIntoView(recipe);
        }
    }

    private void OnEditRecipe(object sender, RoutedEventArgs e)
    {
        if (RecipeList.SelectedItem is not Recipe recipe)
            return;

        // диалог открывается уже заполненным данными выбранного рецепта
        var dialog = new RecipeEditWindow(recipe) { Owner = this };

        if (dialog.ShowDialog() == true)
        {
            // создаём обновлённый объект: фабрика сама подберёт класс по новому времени
            Recipe updated = RecipeService.CreateRecipe(
                dialog.RecipeName, dialog.Minutes, dialog.Ingredients, dialog.Steps, dialog.ImagePath);

            _recipeService.Replace(recipe, updated); // сохранит JSON и вызовет RecipesChanged

            RecipeList.SelectedItem = updated;
            RecipeList.ScrollIntoView(updated);
        }
    }

    private void OnDeleteRecipe(object sender, RoutedEventArgs e)
    {
        if (RecipeList.SelectedItem is not Recipe recipe)
            return;

        // удаление — только после подтверждения (требование задания)
        MessageBoxResult answer = MessageBox.Show(
            $"Удалить рецепт «{recipe.Name}»? Действие нельзя отменить.",
            "Удаление рецепта",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (answer == MessageBoxResult.Yes)
            _recipeService.Remove(recipe); // список обновится через событие RecipesChanged
    }

    // ================= КАРТОЧКА СПРАВА =================

    /// <summary>Заполняет карточку выбранного рецепта.</summary>
    private void UpdateDetails(Recipe recipe)
    {
        if (recipe == null)
        {
            DetailsScroll.Visibility = Visibility.Collapsed;
            EmptyState.Visibility = Visibility.Visible;
            return;
        }

        DetailsScroll.Visibility = Visibility.Visible;
        EmptyState.Visibility = Visibility.Collapsed;

        PhotoBorder.Background = ImageHelper.CreateBrush(recipe.ImagePath);
        NameText.Text = recipe.Name;
        TypeBadgeText.Text = recipe.TypeLabel;  // ПОЛИМОРФИЗМ: у быстрого рецепта — «⚡ Быстрый»
        TimeText.Text = "Время приготовления: " + recipe.TimeText; // «45 мин» или «1 ч 30 мин»
        SummaryText.Text = recipe.GetSummary(); // ПОЛИМОРФИЗМ: виртуальный метод

        // список ингредиентов
        IngredientsPanel.Children.Clear();
        foreach (Ingredient ingredient in recipe.Ingredients)
            IngredientsPanel.Children.Add(CreateIngredientRow(ingredient));

        // пронумерованные шаги
        StepsPanel.Children.Clear();
        int stepNumber = 1;
        foreach (string step in recipe.Steps)
            StepsPanel.Children.Add(CreateStepRow(stepNumber++, step));

        DetailsScroll.ScrollToHome();
    }

    /// <summary>Строка списка ингредиентов: «• Яйца — 3 шт».</summary>
    private FrameworkElement CreateIngredientRow(Ingredient ingredient)
        => new TextBlock
        {
            Text = "• " + ingredient, // метод ToString класса Ingredient
            Margin = new Thickness(0, 0, 0, 5),
            TextWrapping = TextWrapping.Wrap
        };

    /// <summary>Строка шага: «1. Доведите воду до кипения…».</summary>
    private FrameworkElement CreateStepRow(int number, string text)
        => new TextBlock
        {
            Text = $"{number}. {text}",
            Margin = new Thickness(0, 0, 0, 6),
            TextWrapping = TextWrapping.Wrap
        };
}
