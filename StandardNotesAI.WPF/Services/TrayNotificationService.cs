using StandardNotesAI.Core.Interfaces;
using System.Windows.Forms;

namespace StandardNotesAI.WPF.Services;

public class TrayNotificationService : INotificationService
{
    private NotifyIcon? _notifyIcon;

    public void SetNotifyIcon(NotifyIcon icon)
    {
        _notifyIcon = icon;
    }

    public void ShowNotification(string title, string message)
    {
        _notifyIcon?.ShowBalloonTip(3000, title, message, ToolTipIcon.Info);
    }
}
