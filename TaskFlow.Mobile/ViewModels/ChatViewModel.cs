using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskFlow.Mobile.Models;
using TaskFlow.Mobile.Services;

namespace TaskFlow.Mobile.ViewModels;

[QueryProperty(nameof(UserId), "UserId")]
[QueryProperty(nameof(UserName), "UserName")]
public partial class ChatViewModel : BaseViewModel
{
    private readonly ISupabaseService _supabaseService;
    private Guid _otherUserId;

    public ObservableCollection<ChatMessageViewModel> Messages { get; } = [];

    [ObservableProperty]
    private string messageText = string.Empty;

    [ObservableProperty]
    private string otherUserName = string.Empty;

    [ObservableProperty]
    private string otherUserInitials = string.Empty;

    public string UserId
    {
        set
        {
            if (Guid.TryParse(value, out var id))
            {
                _otherUserId = id;
            }
        }
    }

    public string UserName
    {
        set
        {
            OtherUserName = value;
            OtherUserInitials = BuildInitials(value);
            Title = value;
        }
    }

    public ChatViewModel(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }

    [RelayCommand]
    private async Task AppearingAsync()
    {
        await LoadMessagesAsync();
    }

    [RelayCommand]
    private async Task SendAsync()
    {
        var text = MessageText?.Trim();
        if (string.IsNullOrWhiteSpace(text) || IsBusy)
        {
            return;
        }

        MessageText = string.Empty;

        try
        {
            IsBusy = true;

            var success = await _supabaseService.SendMessageAsync(_otherUserId, text);

            if (success)
            {
                // Добавляем сообщение локально
                var newMessage = new ChatMessageViewModel
                {
                    Id = Guid.NewGuid(),
                    SenderId = CurrentUser.User?.Id ?? Guid.Empty,
                    ReceiverId = _otherUserId,
                    Text = text,
                    CreatedAt = DateTime.Now,
                    SenderName = CurrentUser.User?.FullName ?? "Я"
                };

                Messages.Add(newMessage);
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Не удалось отправить сообщение", "OK");
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", $"Ошибка отправки: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadMessagesAsync();
    }

    private async Task LoadMessagesAsync()
    {
        if (_otherUserId == Guid.Empty) return;
        if (CurrentUser.User == null) return;

        try
        {
            IsBusy = true;

            var messages = await _supabaseService.GetChatMessagesAsync(_otherUserId);

            // Помечаем входящие как прочитанные
            await _supabaseService.MarkMessagesAsReadAsync(_otherUserId);

            // Обновляем имена отправителей для всех сообщений
            foreach (var msg in messages)
            {
                if (msg.SenderId == CurrentUser.User.Id)
                {
                    msg.SenderName = CurrentUser.User.FullName;
                }
                else if (msg.SenderId == _otherUserId)
                {
                    msg.SenderName = OtherUserName;
                }
            }

            Messages.Clear();
            foreach (var msg in messages)
            {
                Messages.Add(msg);
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", $"Ошибка загрузки сообщений: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string BuildInitials(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return "??";

        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2
            ? $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant()
            : fullName.Length >= 2 ? fullName[..2].ToUpperInvariant() : fullName.ToUpperInvariant();
    }
}