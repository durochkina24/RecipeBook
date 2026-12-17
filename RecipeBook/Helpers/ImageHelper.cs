using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RecipeBook.Helpers;


public static class ImageHelper
{
    // Картинка, которая показывается, если у рецепта нет своего фото.
    private const string PlaceholderPath = "Images/placeholder.png";

    // кэш, чтобы одна и та же фотография не читалась с диска каждый кадр списка
    private static readonly Dictionary<string, BitmapImage> _cache = new();

    // Возвращает картинку по пути (или заглушку, если путь пустой/битый).
    public static ImageSource LoadImage(string path)
    {
        string key = path ?? string.Empty;
        if (_cache.TryGetValue(key, out BitmapImage cached))
            return cached;

        BitmapImage image = LoadFromDisk(path) ?? LoadFromDisk(PlaceholderPath);
        _cache[key] = image;
        return image;
    }
    // Кисть с фотографией — используется как фон скруглённой рамки
    public static ImageBrush CreateBrush(string path)
        => new(LoadImage(path)) { Stretch = Stretch.UniformToFill };

    private static BitmapImage LoadFromDisk(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        // относительные пути отсчитываются от папки с программой
        string fullPath = Path.IsPathRooted(path)
            ? path
            : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

        if (!File.Exists(fullPath))
            return null;

        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad; // файл не блокируется приложением
        image.UriSource = new Uri(fullPath);
        image.EndInit();
        image.Freeze(); // разрешаем использовать картинку из любого потока
        return image;
    }
}
