using StandardNotesAI.Core.Enums;
using StandardNotesAI.Core.Entities;
using System.Threading.Tasks;

namespace StandardNotesAI.Core.Interfaces;

public interface IAICategorizationService
{
    Task<NoteMetadata> CategorizeTextAsync(string text);
}

public interface INotificationService
{
    void ShowNotification(string title, string message);
}

public interface IQuickCaptureService
{
    void ShowCaptureWindow();
}
