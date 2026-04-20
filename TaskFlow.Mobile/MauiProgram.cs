using MauiIcons.Core;
using CommunityToolkit.Maui;
using MauiIcons.Material;
using HorusStudio.Maui.MaterialDesignControls;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;
using TaskFlow.Mobile.Services;
using TaskFlow.Mobile.ViewModels;
using TaskFlow.Mobile.Views;

namespace TaskFlow.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseMaterialMauiIcons()
            .UseMauiIconsCore(options =>
            {
                options.SetDefaultIconSize(22);
                options.SetDefaultFontOverride(true);
            })
            .UseMaterialDesignControls(options =>
            {
                options.ConfigureStringFormat(new()
                {
                    DateFormat = "dd.MM.yyyy",
                    TimeFormat = "HH:mm"
                });
            })
            .ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<ISupabaseService, SupabaseService>();
        builder.Services.AddSingleton<AppShell>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<MyTasksViewModel>();
        builder.Services.AddTransient<CreateTaskViewModel>();
        builder.Services.AddTransient<ChatListViewModel>();
        builder.Services.AddTransient<ChatViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();

        // Pages
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MyTasksPage>();
        builder.Services.AddTransient<CreateTaskPage>();
        builder.Services.AddTransient<ChatListPage>();
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddTransient<ProfilePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}