using Microsoft.EntityFrameworkCore;
using StandardNotesAI.Core.Entities;

namespace StandardNotesAI.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Note> Notes { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // For MVP simplicity, ensure DB exists on startup
        Database.EnsureCreated();
    }
}
