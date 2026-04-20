using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskFlow.Mobile.Models;
using TaskFlow.Mobile.Services;

namespace TaskFlow.Mobile.ViewModels;

public partial class MyTasksViewModel : BaseViewModel
{
    private readonly ISupabaseService _supabaseService;

    public ObservableCollection<TaskItem> Tasks { get; } = [];
    public ObservableCollection<TaskItem> FilteredTasks { get; } = [];

    public IReadOnlyList<string> StatusFilters => TaskStatuses.Items;

    [ObservableProperty]
    private string selectedStatusFilter = TaskStatuses.All;

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private string currentUserName = "Гость";

    [ObservableProperty]
    private string currentUserRole = "Не авторизован";

    [ObservableProperty]
    private string summaryText = "Задач пока нет";

    [ObservableProperty]
    private string emptyStateMessage = "Задачи не найдены";

    public MyTasksViewModel(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
        Title = "Мои задачи";
    }

    partial void OnSelectedStatusFilterChanged(string value)
    {
        ApplyFilter();
    }

    [RelayCommand]
    private async Task AppearingAsync()
    {
        if (Tasks.Count == 0)
        {
            await LoadTasksAsync();
        }
        else
        {
            UpdateHeader();
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadTasksAsync();
    }

    [RelayCommand]
    private async Task CycleStatusAsync(TaskItem? task)
    {
        if (task is null || IsBusy)
        {
            return;
        }

        await UpdateTaskStatusAsync(task, TaskStatuses.GetNext(task.Status));
    }

    [RelayCommand]
    private async Task ToggleCompletedAsync(TaskItem? task)
    {
        if (task is null || IsBusy)
        {
            return;
        }

        var targetStatus = task.IsCompleted ? TaskStatuses.InProgress : TaskStatuses.Completed;
        await UpdateTaskStatusAsync(task, targetStatus);
    }

    private async Task LoadTasksAsync()
    {
        try
        {
            IsBusy = true;
            IsRefreshing = true;

            var tasks = await _supabaseService.GetTasksForCurrentUserAsync();

            Tasks.Clear();
            foreach (var task in tasks)
            {
                Tasks.Add(task);
            }

            ApplyFilter();
            UpdateHeader();
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    private async Task UpdateTaskStatusAsync(TaskItem task, string newStatus)
    {
        try
        {
            IsBusy = true;

            var updated = await _supabaseService.UpdateTaskStatusAsync(task, newStatus);
            if (!updated)
            {
                return;
            }

            task.Status = newStatus;
            ApplyFilter();
            UpdateHeader();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        var filtered = SelectedStatusFilter == TaskStatuses.All
            ? Tasks
            : Tasks.Where(task => string.Equals(task.Status, SelectedStatusFilter, StringComparison.OrdinalIgnoreCase));

        FilteredTasks.Clear();
        foreach (var task in filtered)
        {
            FilteredTasks.Add(task);
        }

        EmptyStateMessage = SelectedStatusFilter == TaskStatuses.All
            ? "У вас пока нет задач."
            : $"Нет задач со статусом «{SelectedStatusFilter}».";
    }

    private void UpdateHeader()
    {
        CurrentUserName = CurrentUser.User?.FullName ?? "Гость";
        CurrentUserRole = CurrentUser.User?.Role ?? "Не авторизован";

        var doneCount = Tasks.Count(task => task.IsCompleted);
        SummaryText = Tasks.Count == 0
            ? "Задач пока нет"
            : $"{doneCount} из {Tasks.Count} задач выполнено";
    }
}
