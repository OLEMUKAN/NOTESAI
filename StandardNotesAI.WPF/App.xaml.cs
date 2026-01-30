using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StandardNotesAI.Core.Interfaces;
using StandardNotesAI.Infrastructure.Data;
using StandardNotesAI.Infrastructure.Services;
using StandardNotesAI.WPF.Services;
using StandardNotesAI.WPF.ViewModels;
using StandardNotesAI.WPF.Views;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace StandardNotesAI.WPF;

public partial class App : Application
{
    public static IHost? AppHost { get; private set; }

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Infrastructure
                // Using Singleton for DbContext in MVP to allow simple injection into Singleton ViewModels
                services.AddDbContext<AppDbContext>(options => 
                    options.UseSqlite("Data Source=notes.db"), ServiceLifetime.Singleton);
                
                services.AddSingleton<INoteRepository, SqliteNoteRepository>(); 
                services.AddSingleton<IAICategorizationService, RegexCategorizationService>();
                
                // ViewModels
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<QuickCaptureViewModel>();

                // Windows (Self-registration for DI)
                services.AddSingleton<MainWindow>();
                services.AddSingleton<QuickCaptureWindow>();
                
                // Services
                services.AddSingleton<TrayNotificationService>();
                services.AddSingleton<INotificationService>(sp => sp.GetRequiredService<TrayNotificationService>());
                services.AddHostedService<ReminderBackgroundService>();
            })
            .Build();
    }

    private System.Windows.Forms.NotifyIcon? _notifyIcon;

    protected override async void OnStartup(StartupEventArgs e)
    {
        await AppHost!.StartAsync();

        // Setup Tray Icon
        _notifyIcon = new System.Windows.Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Application,
            Visible = true,
            Text = "Standard Notes AI"
        };
        _notifyIcon.DoubleClick += (s, args) => ShowMainWindow();

        // Inject NotifyIcon into Service
        var trayService = AppHost.Services.GetRequiredService<TrayNotificationService>();
        trayService.SetNotifyIcon(_notifyIcon);

        // Show Main Window
        ShowMainWindow();

        base.OnStartup(e);
    }

    public void ShowMainWindow()
    {
        var mainWindow = AppHost!.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
        mainWindow.Activate();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        _notifyIcon?.Dispose();
        await AppHost!.StopAsync();
        base.OnExit(e);
    }
}
