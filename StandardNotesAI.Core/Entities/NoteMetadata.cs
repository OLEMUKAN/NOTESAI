using StandardNotesAI.Core.Enums;
using System;

namespace StandardNotesAI.Core.Entities;

public class NoteMetadata
{
    public NoteCategory Category { get; set; } = NoteCategory.General;
    public DateTime? ReminderTime { get; set; }
}
