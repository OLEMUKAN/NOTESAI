using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using StandardNotesAI.Core.Interfaces;
using StandardNotesAI.Core.Entities;
using StandardNotesAI.WPF.Messages;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace StandardNotesAI.WPF.ViewModels;

public partial class MainViewModel : ObservableObject, IRecipient<NoteCreatedMessage>
{
    private readonly INoteRepository _noteRepository;

    [ObservableProperty]
    private ObservableCollection<Note> _notes = new();

    public MainViewModel(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
        WeakReferenceMessenger.Default.Register(this);
        
        // Initial Load
        LoadNotesAsync().ConfigureAwait(false); 
    }

    [RelayCommand]
    private async Task LoadNotesAsync()
    {
        var notes = await _noteRepository.GetAllAsync();
        Notes.Clear();
        foreach (var note in notes)
        {
            Notes.Add(note);
        }
    }
    
    [RelayCommand]
    private async Task DeleteNoteAsync(Note note)
    {
        if (note == null) return;
        await _noteRepository.DeleteAsync(note.Id);
        Notes.Remove(note);
    }

    public void Receive(NoteCreatedMessage message)
    {
        // Add at top
        System.Windows.Application.Current.Dispatcher.Invoke(() => 
        {
            Notes.Insert(0, message.Value);
        });
    }
}
