using Microsoft.EntityFrameworkCore;
using StudyTasks.Application.Abstractions;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly StudyTasksDbContext _db;

    public CategoryRepository(StudyTasksDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Category>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.Categories
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdForUserAsync(Guid categoryId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.Categories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId, cancellationToken);
    }

    public async Task<bool> NameExistsForUserAsync(
        Guid userId,
        string name,
        Guid? excludeCategoryId,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Categories.Where(c => c.UserId == userId && c.Name == name);
        if (excludeCategoryId.HasValue)
            query = query.Where(c => c.Id != excludeCategoryId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<int> CountStudyCardsByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return _db.StudyCards.CountAsync(c => c.CategoryId == categoryId, cancellationToken);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await _db.Categories.AddAsync(category, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    public void Remove(Category category)
    {
        _db.Categories.Remove(category);
    }
}
