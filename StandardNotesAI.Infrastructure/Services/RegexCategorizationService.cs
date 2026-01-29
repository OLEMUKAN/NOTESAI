using StandardNotesAI.Core.Enums;
using StandardNotesAI.Core.Interfaces;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StandardNotesAI.Infrastructure.Services;

public class RegexCategorizationService : IAICategorizationService
{
    public Task<NoteCategory> CategorizeTextAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Task.FromResult(NoteCategory.General);

        var content = text.ToLowerInvariant();

        if (Regex.IsMatch(content, @"\b(bug|error|crash|fix|issue|fail|exception|broken)\b")) 
            return Task.FromResult(NoteCategory.Bug);
        
        if (Regex.IsMatch(content, @"\b(feature|add|create|new|implement|request|idea|wish)\b")) 
            return Task.FromResult(NoteCategory.FeatureRequest);
        
        if (Regex.IsMatch(content, @"\b(meeting|call|sync|discuss|standup|zoom|teams)\b")) 
            return Task.FromResult(NoteCategory.Meeting);
        
        if (Regex.IsMatch(content, @"\b(todo|do|task|finish|complete|job|work)\b")) 
            return Task.FromResult(NoteCategory.Todo);
        
        if (Regex.IsMatch(content, @"\b(remind|alert|notify|alarm|timer)\b")) 
            return Task.FromResult(NoteCategory.Reminder);

        return Task.FromResult(NoteCategory.General);
    }
}
