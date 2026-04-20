using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Data;
using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private string role = string.Empty;

    [ObservableProperty]
    private string? email;

    [ObservableProperty]
    private string? phone;

    [ObservableProperty]
    private string initials = string.Empty;

    public ProfileViewModel()
    {
        Title = "Профиль";
    }

    public void Refresh()
    {
        var user = CurrentUser.User;
        if (user is null) return;

        FullName = user.FullName;
        Role = user.Role;
        Email = string.IsNullOrWhiteSpace(user.Email) ? "Не указан" : user.Email;
        Phone = string.IsNullOrWhiteSpace(user.Phone) ? "Не указан" : user.Phone;
        Initials = BuildInitials(user.FullName);
    }

    [RelayCommand]
    private void Logout()
    {
        CurrentUser.Logout();
    }

    private static string BuildInitials(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2
            ? $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant()
            : fullName.Length >= 2 ? fullName[..2].ToUpperInvariant() : fullName.ToUpperInvariant();
    }
}