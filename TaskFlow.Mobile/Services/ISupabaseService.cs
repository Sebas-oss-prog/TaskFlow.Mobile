using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Services;

public interface ISupabaseService
{
    Task InitializeAsync();
    Task<User?> SignInAsync(string login, string password);
    Task<List<TaskItem>> GetTasksForCurrentUserAsync();
    Task<bool> UpdateTaskStatusAsync(TaskItem task, string newStatus);
}
