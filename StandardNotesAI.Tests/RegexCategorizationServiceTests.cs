using StandardNotesAI.Core.Enums;
using StandardNotesAI.Infrastructure.Services;
using System;
using System.Threading.Tasks;
using Xunit;

namespace StandardNotesAI.Tests;

public class RegexCategorizationServiceTests
{
    [Fact]
    public async Task CategorizeTextAsync_ReturnsBug_WhenTextContainsBugKeywords()
    {
        // Arrange
        var service = new RegexCategorizationService();
        var text = "We need to fix this crash immediately";

        // Act
        var result = await service.CategorizeTextAsync(text);

        // Assert
        Assert.Equal(NoteCategory.Bug, result.Category);
    }

    [Fact]
    public async Task CategorizeTextAsync_ReturnsMeeting_WhenTextContainsMeetingKeywords()
    {
        // Arrange
        var service = new RegexCategorizationService();
        var text = "Sync with the team at 10am";

        // Act
        var result = await service.CategorizeTextAsync(text);

        // Assert
        Assert.Equal(NoteCategory.Meeting, result.Category);
    }

    [Fact]
    public async Task CategorizeTextAsync_ReturnsGeneral_WhenTextIsGeneric()
    {
        // Arrange
        var service = new RegexCategorizationService();
        var text = "Hello world note";

        // Act
        var result = await service.CategorizeTextAsync(text);

        // Assert
        Assert.Equal(NoteCategory.General, result.Category);
    }

    [Fact]
    public async Task CategorizeTextAsync_SetsReminderTime_WhenTextContainsRelativeTime()
    {
        // Arrange
        var service = new RegexCategorizationService();
        var text = "remind me to wake up in 10 minutes";

        // Act
        var result = await service.CategorizeTextAsync(text);

        // Assert
        Assert.Equal(NoteCategory.Reminder, result.Category);
        Assert.NotNull(result.ReminderTime);
        Assert.True(result.ReminderTime > DateTime.UtcNow);
        Assert.True(result.ReminderTime < DateTime.UtcNow.AddMinutes(11));
    }
}
