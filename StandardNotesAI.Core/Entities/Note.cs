using StandardNotesAI.Core.Enums;
using System;

namespace StandardNotesAI.Core.Entities;

public class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public NoteCategory Category { get; set; } = NoteCategory.General;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReminderTime { get; set; }
    public bool IsCompleted { get; set; }
}
