namespace TaskFlow.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Регистрация маршрутов для страниц, не входящих в табы
        Routing.RegisterRoute("CreateTaskPage", typeof(Views.CreateTaskPage));
        Routing.RegisterRoute("chat", typeof(Views.ChatPage));
    }
}