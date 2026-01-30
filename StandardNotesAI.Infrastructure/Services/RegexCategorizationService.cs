using StandardNotesAI.Core.Enums;
using StandardNotesAI.Core.Entities;
using StandardNotesAI.Core.Interfaces;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StandardNotesAI.Infrastructure.Services;

public class RegexCategorizationService : IAICategorizationService
{
    public Task<NoteMetadata> CategorizeTextAsync(string text)
    {
        var metadata = new NoteMetadata();

        if (string.IsNullOrWhiteSpace(text))
        {
            return Task.FromResult(metadata);
        }

        var content = text.ToLowerInvariant();

        // Categorization
        if (Regex.IsMatch(content, @"\b(bug|error|crash|fix|issue|fail|exception|broken)\b")) 
            metadata.Category = NoteCategory.Bug;
        
        else if (Regex.IsMatch(content, @"\b(feature|add|create|new|implement|request|idea|wish)\b"))
            metadata.Category = NoteCategory.FeatureRequest;
        
        else if (Regex.IsMatch(content, @"\b(meeting|call|sync|discuss|standup|zoom|teams)\b"))
            metadata.Category = NoteCategory.Meeting;
        
        else if (Regex.IsMatch(content, @"\b(todo|do|task|finish|complete|job|work)\b"))
            metadata.Category = NoteCategory.Todo;
        
        else if (Regex.IsMatch(content, @"\b(remind|alert|notify|alarm|timer)\b"))
            metadata.Category = NoteCategory.Reminder;
        else
            metadata.Category = NoteCategory.General;

        // Time Parsing
        // "in X minutes/hours/seconds"
        var timeMatch = Regex.Match(content, @"\bin\s+(\d+)\s+(minute|min|hour|hr|second|sec)s?\b");
        if (timeMatch.Success)
        {
            if (int.TryParse(timeMatch.Groups[1].Value, out int amount))
            {
                var unit = timeMatch.Groups[2].Value;
                if (unit.StartsWith("min"))
                    metadata.ReminderTime = DateTime.UtcNow.AddMinutes(amount);
                else if (unit.StartsWith("hour") || unit.StartsWith("hr"))
                    metadata.ReminderTime = DateTime.UtcNow.AddHours(amount);
                else if (unit.StartsWith("sec"))
                    metadata.ReminderTime = DateTime.UtcNow.AddSeconds(amount);
            }
        }

        return Task.FromResult(metadata);
    }
}
