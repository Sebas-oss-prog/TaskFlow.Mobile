using System.Globalization;

namespace TaskFlow.Mobile.Converters;

public class HasUnreadToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true
            ? Color.FromArgb("#1D4ED8") // Синий, если есть непрочитанные
            : Color.FromArgb("#64748B"); // Серый, если нет
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}