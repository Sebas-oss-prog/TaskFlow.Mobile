using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskFlow.Mobile.Models;
using TaskFlow.Mobile.Services;

namespace TaskFlow.Mobile.ViewModels;

public partial class CreateTaskViewModel : BaseViewModel
{
    private readonly ISupabaseService _supabaseService;

    public ObservableCollection<User> Users { get; } = [];

    public IReadOnlyList<string> Priorities { get; } = ["Низкий", "Средний", "Высокий"];

    [ObservableProperty]
    private string taskTitle = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private User? selectedUser;

    [ObservableProperty]
    private string selectedPriority = "Средний";

    [ObservableProperty]
    private DateTime dueDate = DateTime.Today.AddDays(3);

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isSaved;

    public CreateTaskViewModel(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
        Title = "Новая задача";
    }

    public async Task LoadUsersAsync()
    {
        try
        {
            IsBusy = true;
            var users = await _supabaseService.GetAllUsersAsync();

            // Фильтруем пользователей, исключая председателя/администратора
            var filteredUsers = users.Where(u => !IsAdmin(u)).ToList();

            Users.Clear();
            foreach (var user in filteredUsers)
            {
                Users.Add(user);
            }

            SelectedUser = Users.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось загрузить сотрудников: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Метод для проверки, является ли пользователь администратором/председателем
    private static bool IsAdmin(User user)
    {
        var role = user.Role?.Trim().ToLowerInvariant();
        return role switch
        {
            "председатель" => true,
            "admin" => true,
            "администратор" => true,
            _ => false
        };
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = null;

        if (string.IsNullOrWhiteSpace(TaskTitle))
        {
            ErrorMessage = "Введите название задачи.";
            return;
        }

        if (SelectedUser is null)
        {
            ErrorMessage = "Выберите ответственного сотрудника.";
            return;
        }

        try
        {
            IsBusy = true;

            var task = new TaskItem
            {
                Title = TaskTitle.Trim(),
                Description = Description.Trim(),
                ResponsibleId = SelectedUser.Id,
                Priority = SelectedPriority,
                DueDate = DueDate
            };

            var success = await _supabaseService.CreateTaskAsync(task);

            if (!success)
            {
                ErrorMessage = "Не удалось сохранить задачу. Попробуйте ещё раз.";
                return;
            }

            IsSaved = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private static async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}