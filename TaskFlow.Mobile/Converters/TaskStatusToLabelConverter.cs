using System.Globalization;
using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Converters;

public class TaskStatusToLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var status = value?.ToString();

        return status switch
        {
            TaskStatuses.New => "Начать",
            TaskStatuses.InProgress => "На проверку",
            TaskStatuses.InReview => "Завершить",
            TaskStatuses.Completed => "Сначала",
            _ => "Изменить"
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
