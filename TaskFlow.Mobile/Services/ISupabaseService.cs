using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Services;

public interface ISupabaseService
{
    Task InitializeAsync();

    // --- Авторизация ---
    Task<User?> SignInAsync(string login, string password);

    // --- Задачи ---
    Task<List<TaskItemViewModel>> GetTasksForCurrentUserAsync();
    Task<bool> UpdateTaskStatusAsync(TaskItem task, string newStatus);
    Task<List<User>> GetAllUsersAsync();
    Task<bool> CreateTaskAsync(TaskItem task);

    // --- Чат ---
    Task<List<ChatMessageViewModel>> GetChatMessagesAsync(Guid otherUserId);
    Task<bool> SendMessageAsync(Guid receiverId, string text);
    Task MarkMessagesAsReadAsync(Guid senderId);
    Task<Dictionary<Guid, ChatMessage>> GetLastMessagesAsync();
}