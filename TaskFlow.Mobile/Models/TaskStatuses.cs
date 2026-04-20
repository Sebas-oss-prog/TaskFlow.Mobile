namespace TaskFlow.Mobile.Models;

public static class TaskStatuses
{
    public const string All = "Все";
    public const string New = "Новая";
    public const string InProgress = "В работе";
    public const string InReview = "На проверке";
    public const string Completed = "Выполнено";

    public static readonly IReadOnlyList<string> Items =
    [
        All,
        New,
        InProgress,
        InReview,
        Completed
    ];

    public static string GetNext(string currentStatus) => currentStatus switch
    {
        New => InProgress,
        InProgress => InReview,
        InReview => Completed,
        _ => New
    };
}
