namespace RecipeBook.Helpers;


// Форматирует время приготовления по-русски: 45 минут, 1 час, 1 час 30 минут, 2 часа 15 минут.
public static class TimeFormatter
{
    //Полная форма: «1 час 30 минут», «45 минут».
    public static string Format(int totalMinutes)
    {
        if (totalMinutes < 60)
            return $"{totalMinutes} {Plural(totalMinutes, "минута", "минуты", "минут")}";

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        string hoursText = $"{hours} {Plural(hours, "час", "часа", "часов")}";
        if (minutes == 0)
            return hoursText;

        return $"{hoursText} {minutes} {Plural(minutes, "минута", "минуты", "минут")}";
    }

    //Форма для фразы «до»: «до 1 часа», «до 1 часа 30 минут».
    public static string FormatAfter(int totalMinutes)
    {
        if (totalMinutes < 60)
            return $"{totalMinutes} {Plural(totalMinutes, "минуты", "минут", "минут")}";

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        string hoursText = $"{hours} {Plural(hours, "часа", "часов", "часов")}";
        if (minutes == 0)
            return hoursText;

        return $"{hoursText} {minutes} {Plural(minutes, "минуты", "минут", "минут")}";
    }

    //Короткая форма для бейджей: «45 мин», «1 ч 30 мин», «2 ч».
    public static string FormatShort(int totalMinutes)
    {
        if (totalMinutes < 60)
            return $"{totalMinutes} мин";

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;
        return minutes == 0 ? $"{hours} ч" : $"{hours} ч {minutes} мин";
    }

    //Склонение русских слов: 1 минута, 2 минуты, 5 минут.
    private static string Plural(int n, string one, string few, string many)
    {
        if (n % 10 == 1 && n % 100 != 11)
            return one;
        if (n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14))
            return few;
        return many;
    }
}
