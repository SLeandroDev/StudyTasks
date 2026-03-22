using StudyTasks.Domain.Entities;

namespace StudyTasks.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Category?> GetByIdForUserAsync(Guid categoryId, Guid userId, CancellationToken cancellationToken = default);

    Task<bool> NameExistsForUserAsync(
        Guid userId,
        string name,
        Guid? excludeCategoryId,
        CancellationToken cancellationToken = default);

    Task<int> CountStudyCardsByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

    Task AddAsync(Category category, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    void Remove(Category category);
}
