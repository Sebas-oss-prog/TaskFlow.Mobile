using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskFlow.Mobile.Models;
using TaskFlow.Mobile.Services;

namespace TaskFlow.Mobile.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly ISupabaseService _supabaseService;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string? errorMessage;

    public LoginViewModel(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
        Title = "Авторизация";
    }

    [RelayCommand]
    private async Task SignInAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ErrorMessage = null;

        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль.";
            return;
        }

        try
        {
            IsBusy = true;

            var user = await _supabaseService.SignInAsync(Login, Password);
            if (user is null)
            {
                ErrorMessage = "Неверный логин, пароль или пользователь заблокирован.";
                return;
            }

            CurrentUser.Login(user);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка подключения: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
