using Supabase;
using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Services;

public class SupabaseService : ISupabaseService
{
    private const string SupabaseUrl = "https://bycusssvkhqtndugmrlv.supabase.co";
    private const string SupabaseKey = "sb_publishable_3rWpTadtQciSBsLGMR9aGQ_ABEQNOjr";

    private readonly Client _client;
    private bool _isInitialized;

    public SupabaseService()
    {
        _client = new Client(SupabaseUrl, SupabaseKey, new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = false
        });
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized)
        {
            return;
        }

        await _client.InitializeAsync();
        _isInitialized = true;
    }

    // -------------------------------------------------------------------------
    // Авторизация
    // -------------------------------------------------------------------------

    public async Task<User?> SignInAsync(string login, string password)
    {
        await InitializeAsync();

        var response = await _client
            .From<User>()
            .Filter("login", Supabase.Postgrest.Constants.Operator.Equals, login.Trim())
            .Filter("password", Supabase.Postgrest.Constants.Operator.Equals, password)
            .Get();

        var user = response.Models?.FirstOrDefault();

        if (user is null || user.IsBlocked)
        {
            return null;
        }

        return user;
    }

    // -------------------------------------------------------------------------
    // Задачи
    // -------------------------------------------------------------------------

    public async Task<List<TaskItemViewModel>> GetTasksForCurrentUserAsync()
    {
        await InitializeAsync();

        List<TaskItem> tasks;

        if (CurrentUser.IsAdmin)
        {
            var response = await _client
                .From<TaskItem>()
                .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            tasks = response.Models ?? new List<TaskItem>();
        }
        else if (CurrentUser.User is not null)
        {
            var response = await _client
                .From<TaskItem>()
                .Filter("responsible_id", Supabase.Postgrest.Constants.Operator.Equals, CurrentUser.User.Id.ToString())
                .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            tasks = response.Models ?? new List<TaskItem>();
        }
        else
        {
            tasks = new List<TaskItem>();
        }

        return await EnrichTasksWithUserNamesAsync(tasks);
    }

    public async Task<bool> UpdateTaskStatusAsync(TaskItem task, string newStatus)
    {
        await InitializeAsync();

        task.Status = newStatus;
        task.UpdatedAt = DateTime.Now;

        var response = await _client
            .From<TaskItem>()
            .Update(task);

        return response.ResponseMessage?.IsSuccessStatusCode == true;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        await InitializeAsync();

        var response = await _client
            .From<User>()
            .Filter("is_blocked", Supabase.Postgrest.Constants.Operator.Equals, "false")
            .Order("full_name", Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();

        return response.Models ?? new List<User>();
    }

    public async Task<bool> CreateTaskAsync(TaskItem task)
    {
        await InitializeAsync();

        task.Id = Guid.NewGuid();
        task.CreatedAt = DateTime.Now;
        task.UpdatedAt = DateTime.Now;
        task.AssignedById = CurrentUser.User?.Id;
        task.Status = TaskStatuses.New;

        var response = await _client
            .From<TaskItem>()
            .Insert(task);

        return response.ResponseMessage?.IsSuccessStatusCode == true;
    }

    // -------------------------------------------------------------------------
    // Чат
    // -------------------------------------------------------------------------

    public async Task<List<ChatMessageViewModel>> GetChatMessagesAsync(Guid otherUserId)
    {
        await InitializeAsync();

        var myId = CurrentUser.User?.Id ?? Guid.Empty;
        if (myId == Guid.Empty) return new List<ChatMessageViewModel>();

        var response = await _client
            .From<ChatMessage>()
            .Filter("sender_id", Supabase.Postgrest.Constants.Operator.In,
                new[] { myId.ToString(), otherUserId.ToString() })
            .Filter("receiver_id", Supabase.Postgrest.Constants.Operator.In,
                new[] { myId.ToString(), otherUserId.ToString() })
            .Order("created_at", Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();

        var messages = response.Models ?? new List<ChatMessage>();

        // Фильтруем и преобразуем во ViewModel
        var filteredMessages = messages
            .Where(m =>
                (m.SenderId == myId && m.ReceiverId == otherUserId) ||
                (m.SenderId == otherUserId && m.ReceiverId == myId))
            .Select(m => new ChatMessageViewModel
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Text = m.Text,
                CreatedAt = m.CreatedAt,
                IsRead = m.IsRead
            })
            .ToList();

        return filteredMessages;
    }

    public async Task<bool> SendMessageAsync(Guid receiverId, string text)
    {
        await InitializeAsync();

        var message = new ChatMessage
        {
            Id = Guid.NewGuid(),
            SenderId = CurrentUser.User!.Id,
            ReceiverId = receiverId,
            Text = text.Trim(),
            CreatedAt = DateTime.Now,
            IsRead = false
        };

        var response = await _client
            .From<ChatMessage>()
            .Insert(message);

        return response.ResponseMessage?.IsSuccessStatusCode == true;
    }

    public async Task MarkMessagesAsReadAsync(Guid senderId)
    {
        await InitializeAsync();

        var myId = CurrentUser.User!.Id;

        await _client
            .From<ChatMessage>()
            .Filter("sender_id", Supabase.Postgrest.Constants.Operator.Equals, senderId.ToString())
            .Filter("receiver_id", Supabase.Postgrest.Constants.Operator.Equals, myId.ToString())
            .Filter("is_read", Supabase.Postgrest.Constants.Operator.Equals, "false")
            .Set(m => m.IsRead, true)
            .Update();
    }

    public async Task<Dictionary<Guid, ChatMessage>> GetLastMessagesAsync()
    {
        await InitializeAsync();

        var myId = CurrentUser.User!.Id;

        var response = await _client
            .From<ChatMessage>()
            .Filter("sender_id", Supabase.Postgrest.Constants.Operator.In,
                new[] { myId.ToString() })
            .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
            .Get();

        var sent = response.Models ?? new List<ChatMessage>();

        var response2 = await _client
            .From<ChatMessage>()
            .Filter("receiver_id", Supabase.Postgrest.Constants.Operator.In,
                new[] { myId.ToString() })
            .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
            .Get();

        var received = response2.Models ?? new List<ChatMessage>();

        var all = sent.Concat(received)
            .OrderByDescending(m => m.CreatedAt);

        var result = new Dictionary<Guid, ChatMessage>();

        foreach (var msg in all)
        {
            var otherId = msg.SenderId == myId ? msg.ReceiverId : msg.SenderId;

            if (!result.ContainsKey(otherId))
            {
                result[otherId] = msg;
            }
        }

        return result;
    }

    // -------------------------------------------------------------------------
    // Вспомогательные методы
    // -------------------------------------------------------------------------

    private async Task<List<TaskItemViewModel>> EnrichTasksWithUserNamesAsync(List<TaskItem> tasks)
    {
        var result = new List<TaskItemViewModel>();

        var userIds = tasks
            .SelectMany(task => new[] { task.ResponsibleId, task.AssignedById })
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray();

        Dictionary<Guid, string> users = new Dictionary<Guid, string>();

        if (userIds.Length > 0)
        {
            var usersResponse = await _client
                .From<User>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.In, userIds.Select(x => x.ToString()).ToArray())
                .Get();

            users = (usersResponse.Models ?? new List<User>()).ToDictionary(user => user.Id, user => user.FullName);
        }

        foreach (var task in tasks)
        {
            var viewModel = new TaskItemViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                ResponsibleId = task.ResponsibleId,
                AssignedById = task.AssignedById,
                DueDate = task.DueDate,
                Status = task.Status,
                Priority = task.Priority,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                ResponsibleName = task.ResponsibleId.HasValue && users.TryGetValue(task.ResponsibleId.Value, out var responsible)
                    ? responsible
                    : "Не назначен",
                AssignedByName = task.AssignedById.HasValue && users.TryGetValue(task.AssignedById.Value, out var assignedBy)
                    ? assignedBy
                    : "Система"
            };

            result.Add(viewModel);
        }

        return result;
    }
}