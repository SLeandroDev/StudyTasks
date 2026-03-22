using StudyTasks.Domain.Entities;
using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Abstractions;

public interface IStudyCardRepository
{
    Task<IReadOnlyList<StudyCard>> ListAsync(
        Guid userId,
        Guid? studyTrackId,
        CardStatus? status,
        Guid? categoryId,
        CancellationToken cancellationToken = default);

    Task<StudyCard?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(StudyCard card, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
