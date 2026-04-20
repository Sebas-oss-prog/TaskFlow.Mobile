using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class ChatPage : ContentPage
{
    private readonly ChatViewModel _viewModel;

    public ChatPage(ChatViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // Привязываем событие Return к команде отправки
        MessageEntry.Completed += OnEntryCompleted;
    }

    private async void OnEntryCompleted(object? sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
            await _viewModel.SendCommand.ExecuteAsync(null);
            entry.Focus();
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AppearingCommand.ExecuteAsync(null);

        // Прокручиваем к последнему сообщению
        if (MessagesCollection.ItemsSource?.Cast<object>().Any() == true)
        {
            MessagesCollection.ScrollTo(MessagesCollection.ItemsSource.Cast<object>().Last(), position: ScrollToPosition.End);
        }
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        // Прокручиваем к последнему сообщению при изменении размера
        if (MessagesCollection.ItemsSource?.Cast<object>().Any() == true)
        {
            MessagesCollection.ScrollTo(MessagesCollection.ItemsSource.Cast<object>().Last(), position: ScrollToPosition.End);
        }
    }
}