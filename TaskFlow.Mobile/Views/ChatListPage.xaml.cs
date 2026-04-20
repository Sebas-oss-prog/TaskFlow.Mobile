using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class ChatListPage : ContentPage
{
    private readonly ChatListViewModel _viewModel;

    public ChatListPage(ChatListViewModel viewModel)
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