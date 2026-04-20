using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class CreateTaskPage : ContentPage
{
    private readonly CreateTaskViewModel _viewModel;

    public CreateTaskPage(CreateTaskViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadUsersAsync();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        // Проверяем результат сохранения и уходим назад, если сохранено
        if (_viewModel.IsSaved)
        {
            Shell.Current.SendBackButtonPressed();
        }
    }
}