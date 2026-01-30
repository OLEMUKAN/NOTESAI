using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using StandardNotesAI.Core.Interfaces;
using StandardNotesAI.Core.Entities;
using StandardNotesAI.WPF.Messages;

namespace StandardNotesAI.WPF.ViewModels;

public partial class QuickCaptureViewModel : ObservableObject
{
    private readonly IAICategorizationService _categorizationService;
    private readonly INoteRepository _noteRepository;

    [ObservableProperty]
    private string _noteContent = string.Empty;

    public event Action? OnRequestClose;

    public QuickCaptureViewModel(IAICategorizationService categorizationService, INoteRepository noteRepository)
    {
        _categorizationService = categorizationService;
        _noteRepository = noteRepository;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(NoteContent)) return;

        var metadata = await _categorizationService.CategorizeTextAsync(NoteContent);
        
        var note = new Note 
        { 
            Content = NoteContent, 
            Category = metadata.Category,
            ReminderTime = metadata.ReminderTime,
            CreatedAt = DateTime.UtcNow
        };

        await _noteRepository.AddAsync(note);

        // Notify Dashboard
        WeakReferenceMessenger.Default.Send(new NoteCreatedMessage(note));
        
        NoteContent = string.Empty; // Reset
        OnRequestClose?.Invoke();
    }

    [RelayCommand]
    private void Close()
    {
        OnRequestClose?.Invoke();
    }
}
