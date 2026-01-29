using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using StandardNotesAI.Core.Interfaces;
using StandardNotesAI.Core.Enums;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StandardNotesAI.WPF.Services;

public class ReminderBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public ReminderBackgroundService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait a bit on startup
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var repo = scope.ServiceProvider.GetRequiredService<INoteRepository>();
                    // Note: INotificationService is essentially the TrayIcon logic in App, 
                    // or we can use the QuickCaptureWindow? 
                    // For MVP simplicity, accessing App's NotifyIcon via Dispatcher.
                    
                    var notes = await repo.GetAllAsync();
                    var pendingReminders = notes
                        .Where(n => !n.IsCompleted && (n.Category == NoteCategory.Reminder || n.Category == NoteCategory.Todo))
                        .ToList();

                    if (pendingReminders.Any())
                    {
                        var randomNote = pendingReminders[new Random().Next(pendingReminders.Count)];
                        
                        // Notify
                        System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            // Using reflection/access to App's NotifyIcon would be cleaner with a service,
                            // but let's just use a simple MessageBox or Balloon if we can access it.
                            // Better: Inject INotificationService implemented by App or a service.
                            // I'll define `TrayNotificationService` properly.
                            
                            var notificationService = scope.ServiceProvider.GetService<INotificationService>();
                            notificationService?.ShowNotification("Standard Notes AI Reminder", randomNote.Content);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Log?
            }

            // Check every 5 minutes
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); 
        }
    }
}
