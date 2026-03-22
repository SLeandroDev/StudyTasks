using Microsoft.EntityFrameworkCore;
using StudyTasks.Application.Abstractions;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Infrastructure.Persistence.Repositories;

public sealed class StudyTrackRepository : IStudyTrackRepository
{
    private readonly StudyTasksDbContext _db;

    public StudyTrackRepository(StudyTasksDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(StudyTrack track, CancellationToken cancellationToken = default)
    {
        await _db.StudyTracks.AddAsync(track, cancellationToken);
    }

    public async Task<StudyTrack?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.StudyTracks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<StudyTrack>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.StudyTracks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
