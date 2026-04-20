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

    public async Task<List<TaskItem>> GetTasksForCurrentUserAsync()
    {
        await InitializeAsync();

        List<TaskItem> tasks;

        if (CurrentUser.IsAdmin)
        {
            var response = await _client
                .From<TaskItem>()
                .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            tasks = response.Models ?? [];
        }
        else if (CurrentUser.User is not null)
        {
            var response = await _client
                .From<TaskItem>()
                .Filter("responsible_id", Supabase.Postgrest.Constants.Operator.Equals, CurrentUser.User.Id.ToString())
                .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            tasks = response.Models ?? [];
        }
        else
        {
            tasks = [];
        }

        await EnrichTasksWithUserNamesAsync(tasks);
        return tasks;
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

    private async Task EnrichTasksWithUserNamesAsync(List<TaskItem> tasks)
    {
        var userIds = tasks
            .SelectMany(task => new[] { task.ResponsibleId, task.AssignedById })
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray();

        if (userIds.Length == 0)
        {
            return;
        }

        var usersResponse = await _client
            .From<User>()
            .Filter("id", Supabase.Postgrest.Constants.Operator.In, userIds.Select(x => x.ToString()).ToArray())
            .Get();

        var users = (usersResponse.Models ?? []).ToDictionary(user => user.Id, user => user.FullName);

        foreach (var task in tasks)
        {
            task.ResponsibleName = task.ResponsibleId.HasValue && users.TryGetValue(task.ResponsibleId.Value, out var responsible)
                ? responsible
                : "Не назначен";

            task.AssignedByName = task.AssignedById.HasValue && users.TryGetValue(task.AssignedById.Value, out var assignedBy)
                ? assignedBy
                : "Система";
        }
    }
}
