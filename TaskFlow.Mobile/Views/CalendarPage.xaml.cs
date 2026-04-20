using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class CalendarPage : ContentPage
{
    public CalendarPage(CalendarViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
