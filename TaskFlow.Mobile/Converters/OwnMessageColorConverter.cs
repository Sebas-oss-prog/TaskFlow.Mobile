using System.Globalization;

namespace TaskFlow.Mobile.Converters;

public class OwnMessageColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true
            ? Color.FromArgb("#1D4ED8") // Синий для своих сообщений
            : Color.FromArgb("#334155"); // Темно-серый для чужих
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}