using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class TemplatesPage : ContentPage
{
    public TemplatesPage(TemplatesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
