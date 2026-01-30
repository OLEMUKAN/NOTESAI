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
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var repo = scope.ServiceProvider.GetRequiredService<INoteRepository>();
                    var notificationService = scope.ServiceProvider.GetService<INotificationService>();
                    
                    var notes = await repo.GetAllAsync();

                    // Check for due reminders
                    var dueNotes = notes
                        .Where(n => !n.IsCompleted && n.ReminderTime.HasValue && n.ReminderTime.Value <= DateTime.UtcNow)
                        .ToList();

                    foreach (var note in dueNotes)
                    {
                        // Notify
                        System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            notificationService?.ShowNotification("Standard Notes AI Reminder", note.Content);
                        });

                        // Clear reminder so we don't spam
                        note.ReminderTime = null;
                        await repo.UpdateAsync(note);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log?
            }

            // Check every 1 minute
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
