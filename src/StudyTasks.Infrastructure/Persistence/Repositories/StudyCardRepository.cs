using Microsoft.EntityFrameworkCore;
using StudyTasks.Application.Abstractions;
using StudyTasks.Domain.Entities;
using StudyTasks.Domain.Enums;

namespace StudyTasks.Infrastructure.Persistence.Repositories;

public sealed class StudyCardRepository : IStudyCardRepository
{
    private readonly StudyTasksDbContext _db;

    public StudyCardRepository(StudyTasksDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(StudyCard card, CancellationToken cancellationToken = default)
    {
        await _db.StudyCards.AddAsync(card, cancellationToken);
    }

    public async Task<StudyCard?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.StudyCards
            .Include(c => c.Category)
            .Include(c => c.StudyTrack)
            .FirstOrDefaultAsync(c => c.Id == id && c.StudyTrack.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<StudyCard>> ListAsync(
        Guid userId,
        Guid? studyTrackId,
        CardStatus? status,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = _db.StudyCards
            .Include(c => c.Category)
            .Include(c => c.StudyTrack)
            .Where(c => c.StudyTrack.UserId == userId);

        if (studyTrackId.HasValue)
            query = query.Where(c => c.StudyTrackId == studyTrackId.Value);

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        if (categoryId.HasValue)
            query = query.Where(c => c.CategoryId == categoryId.Value);

        return await query
            .OrderBy(c => c.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
