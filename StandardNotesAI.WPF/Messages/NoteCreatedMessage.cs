using CommunityToolkit.Mvvm.Messaging.Messages;
using StandardNotesAI.Core.Entities;

namespace StandardNotesAI.WPF.Messages;

public class NoteCreatedMessage : ValueChangedMessage<Note>
{
    public NoteCreatedMessage(Note note) : base(note)
    {
    }
}
