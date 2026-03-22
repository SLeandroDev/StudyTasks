using StudyTasks.Application.Abstractions;
using StudyTasks.Application.Common;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Application.Categories;

public sealed class CategoryService : ICategoryService
{
    private const int MaxNameLength = 120;

    private readonly ICategoryRepository _categories;
    private readonly ICurrentUser _currentUser;

    public CategoryService(ICategoryRepository categories, ICurrentUser currentUser)
    {
        _categories = categories;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CategoryResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var items = await _categories.ListByUserAsync(_currentUser.UserId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdForUserAsync(id, _currentUser.UserId, cancellationToken);
        if (category is null)
            throw new NotFoundException("Category not found.");

        return Map(category);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var name = ValidateAndNormalizeName(request.Name);

        var userId = _currentUser.UserId;
        if (await _categories.NameExistsForUserAsync(userId, name, excludeCategoryId: null, cancellationToken))
            throw new ConflictException("A category with this name already exists.");

        var category = new Category
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name
        };

        await _categories.AddAsync(category, cancellationToken);
        await _categories.SaveChangesAsync(cancellationToken);

        return Map(category);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var name = ValidateAndNormalizeName(request.Name);

        var userId = _currentUser.UserId;
        var category = await _categories.GetByIdForUserAsync(id, userId, cancellationToken);
        if (category is null)
            throw new NotFoundException("Category not found.");

        if (await _categories.NameExistsForUserAsync(userId, name, excludeCategoryId: id, cancellationToken))
            throw new ConflictException("A category with this name already exists.");

        category.Name = name;
        await _categories.SaveChangesAsync(cancellationToken);

        return Map(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        var category = await _categories.GetByIdForUserAsync(id, userId, cancellationToken);
        if (category is null)
            throw new NotFoundException("Category not found.");

        var inUse = await _categories.CountStudyCardsByCategoryIdAsync(id, cancellationToken);
        if (inUse > 0)
            throw new AppValidationException(
                "Cannot delete this category while it is assigned to one or more study cards. Remove or change the category on those cards first.");

        _categories.Remove(category);
        await _categories.SaveChangesAsync(cancellationToken);
    }

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new AppValidationException("Name is required.");

        var trimmed = name.Trim();
        if (trimmed.Length > MaxNameLength)
            throw new AppValidationException($"Name must be at most {MaxNameLength} characters.");

        return trimmed;
    }

    private static CategoryResponse Map(Category c) =>
        new() { Id = c.Id, Name = c.Name };
}
