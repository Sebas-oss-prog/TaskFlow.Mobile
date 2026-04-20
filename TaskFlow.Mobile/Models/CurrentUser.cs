namespace TaskFlow.Mobile.Models;

public static class CurrentUser
{
    private static User? _user;

    public static event EventHandler? UserChanged;

    public static User? User
    {
        get => _user;
        private set
        {
            _user = value;
            UserChanged?.Invoke(null, EventArgs.Empty);
        }
    }

    public static bool IsLoggedIn => User is not null;

    public static bool IsAdmin => User?.Role?.Trim().ToLowerInvariant() switch
    {
        "председатель" => true,
        "admin" => true,
        "администратор" => true,
        _ => false
    };

    public static void Login(User user) => User = user;

    public static void Logout() => User = null;
}
