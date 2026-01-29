using Microsoft.EntityFrameworkCore;
using StandardNotesAI.Core.Entities;
using StandardNotesAI.Core.Interfaces;
using StandardNotesAI.Infrastructure.Data;

namespace StandardNotesAI.Infrastructure.Data;

public class SqliteNoteRepository : INoteRepository
{
    private readonly AppDbContext _context;

    public SqliteNoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Note>> GetAllAsync()
    {
        return await _context.Notes.OrderByDescending(n => n.CreatedAt).ToListAsync();
    }

    public async Task<Note?> GetByIdAsync(Guid id)
    {
        return await _context.Notes.FindAsync(id);
    }

    public async Task AddAsync(Note note)
    {
        await _context.Notes.AddAsync(note);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Note note)
    {
        _context.Notes.Update(note);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var note = await GetByIdAsync(id);
        if (note != null)
        {
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
        }
    }
}
