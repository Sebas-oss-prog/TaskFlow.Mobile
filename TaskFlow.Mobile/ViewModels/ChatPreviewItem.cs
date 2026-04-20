using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskFlow.Mobile.Models;
using TaskFlow.Mobile.Services;

namespace TaskFlow.Mobile.ViewModels;

// Элемент списка чатов — сотрудник + последнее сообщение
public partial class ChatPreviewItem : ObservableObject
{
    public User User { get; init; } = null!;

    [ObservableProperty]
    private string lastMessageText = "Нет сообщений";

    [ObservableProperty]
    private string lastMessageTime = string.Empty;

    [ObservableProperty]
    private bool hasUnread;

    public string Initials => BuildInitials(User.FullName);

    private static string BuildInitials(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2
            ? $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant()
            : fullName.Length >= 2 ? fullName[..2].ToUpperInvariant() : fullName.ToUpperInvariant();
    }
}

public partial class ChatListViewModel : BaseViewModel
{
    private readonly ISupabaseService _supabaseService;

    public ObservableCollection<ChatPreviewItem> Chats { get; } = [];

    [ObservableProperty]
    private bool isRefreshing;

    public ChatListViewModel(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
        Title = "Чаты";
    }

    [RelayCommand]
    private async Task AppearingAsync()
    {
        await LoadChatsAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadChatsAsync();
    }

    [RelayCommand]
    private async Task OpenChatAsync(ChatPreviewItem? item)
    {
        if (item is null) return;

        await Shell.Current.GoToAsync("chat", new Dictionary<string, object>
        {
            ["UserId"] = item.User.Id.ToString(),
            ["UserName"] = item.User.FullName
        });
    }

    private async Task LoadChatsAsync()
    {
        try
        {
            IsBusy = true;
            IsRefreshing = true;

            // Загружаем всех пользователей (кроме себя)
            var allUsers = await _supabaseService.GetAllUsersAsync();
            var others = allUsers.Where(u => u.Id != CurrentUser.User?.Id).ToList();

            // Загружаем последние сообщения для каждого собеседника
            var lastMessages = await _supabaseService.GetLastMessagesAsync();

            Chats.Clear();

            // Сортируем: сначала те у кого есть переписка (по дате), потом остальные
            var withMessages = others
                .Where(u => lastMessages.ContainsKey(u.Id))
                .OrderByDescending(u => lastMessages[u.Id].CreatedAt);

            var withoutMessages = others
                .Where(u => !lastMessages.ContainsKey(u.Id))
                .OrderBy(u => u.FullName);

            foreach (var user in withMessages.Concat(withoutMessages))
            {
                var preview = new ChatPreviewItem { User = user };

                if (lastMessages.TryGetValue(user.Id, out var lastMsg))
                {
                    // Проверяем, является ли сообщение собственным
                    bool isOwn = lastMsg.SenderId == CurrentUser.User?.Id;
                    var prefix = isOwn ? "Вы: " : string.Empty;

                    preview.LastMessageText = prefix + (lastMsg.Text.Length > 40
                        ? lastMsg.Text[..40] + "..."
                        : lastMsg.Text);

                    preview.LastMessageTime = lastMsg.CreatedAt.Date == DateTime.Today
                        ? lastMsg.CreatedAt.ToString("HH:mm")
                        : lastMsg.CreatedAt.ToString("dd.MM");

                    preview.HasUnread = !isOwn && !lastMsg.IsRead;
                }

                Chats.Add(preview);
            }
        }
        catch (Exception)
        {
            // Список просто останется пустым
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }
}