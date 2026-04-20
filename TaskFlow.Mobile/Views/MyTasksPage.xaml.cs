using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class MyTasksPage : ContentPage
{
    private readonly MyTasksViewModel _viewModel;

    public MyTasksPage(MyTasksViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AppearingCommand.ExecuteAsync(null);
    }
}
