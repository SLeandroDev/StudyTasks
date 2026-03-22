using StudyTasks.Domain.Entities;

namespace StudyTasks.Application.Abstractions;

public interface IStudyTrackRepository
{
    Task<IReadOnlyList<StudyTrack>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<StudyTrack?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(StudyTrack track, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
