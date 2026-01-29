using StandardNotesAI.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StandardNotesAI.Core.Interfaces;

public interface INoteRepository
{
    Task<List<Note>> GetAllAsync();
    Task<Note?> GetByIdAsync(Guid id);
    Task AddAsync(Note note);
    Task UpdateAsync(Note note);
    Task DeleteAsync(Guid id);
}
