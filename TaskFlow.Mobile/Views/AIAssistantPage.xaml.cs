using TaskFlow.Mobile.ViewModels;

namespace TaskFlow.Mobile.Views;

public partial class AIAssistantPage : ContentPage
{
    public AIAssistantPage(AiAssistantViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
