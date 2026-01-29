using StandardNotesAI.Core.Enums;

namespace StandardNotesAI.Core.Interfaces;

public interface IAICategorizationService
{
    Task<NoteCategory> CategorizeTextAsync(string text);
}

public interface INotificationService
{
    void ShowNotification(string title, string message);
}

public interface IQuickCaptureService
{
    void ShowCaptureWindow();
}
