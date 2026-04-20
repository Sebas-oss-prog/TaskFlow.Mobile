using System.Globalization;
using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Converters;

public class TaskStatusToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var status = value?.ToString();

        return status switch
        {
            TaskStatuses.New => Color.FromArgb("#2563EB"),
            TaskStatuses.InProgress => Color.FromArgb("#F59E0B"),
            TaskStatuses.InReview => Color.FromArgb("#8B5CF6"),
            TaskStatuses.Completed => Color.FromArgb("#16A34A"),
            _ => Color.FromArgb("#64748B")
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
