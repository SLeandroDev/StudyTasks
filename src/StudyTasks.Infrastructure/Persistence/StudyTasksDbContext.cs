using Microsoft.EntityFrameworkCore;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Infrastructure.Persistence;

public sealed class StudyTasksDbContext : DbContext
{
    public StudyTasksDbContext(DbContextOptions<StudyTasksDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<StudyTrack> StudyTracks => Set<StudyTrack>();
    public DbSet<StudyCard> StudyCards => Set<StudyCard>();
    public DbSet<ChecklistItem> ChecklistItems => Set<ChecklistItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudyTasksDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
