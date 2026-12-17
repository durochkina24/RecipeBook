using System.Globalization;
using System.Windows.Data;

namespace RecipeBook.Helpers;

/// Конвертер для XAML-привязок: превращает строку-путь в готовую картинку для интерфейса. Фото подбирает ImageHelper.
public class ImagePathToSourceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => ImageHelper.LoadImage(value as string);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
