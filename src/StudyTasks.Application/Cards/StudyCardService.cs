using StudyTasks.Application.Abstractions;
using StudyTasks.Application.Common;
using StudyTasks.Domain.Entities;
using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Cards;

public sealed class StudyCardService : IStudyCardService
{
    private readonly IStudyCardRepository _cards;
    private readonly IStudyTrackRepository _tracks;
    private readonly ICategoryRepository _categories;
    private readonly ICurrentUser _currentUser;

    public StudyCardService(
        IStudyCardRepository cards,
        IStudyTrackRepository tracks,
        ICategoryRepository categories,
        ICurrentUser currentUser)
    {
        _cards = cards;
        _tracks = tracks;
        _categories = categories;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CardResponse>> ListAsync(
        Guid? studyTrackId,
        CardStatus? status,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        var items = await _cards.ListAsync(_currentUser.UserId, studyTrackId, status, categoryId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<CardResponse> CreateAsync(CreateCardRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new AppValidationException("Title is required.");

        var userId = _currentUser.UserId;
        var track = await _tracks.GetByIdAsync(request.StudyTrackId, userId, cancellationToken);
        if (track is null)
            throw new NotFoundException("Study track not found.");

        if (request.CategoryId.HasValue)
        {
            var category = await _categories.GetByIdForUserAsync(request.CategoryId.Value, userId, cancellationToken);
            if (category is null)
                throw new AppValidationException("Category not found.");
        }

        var now = DateTime.UtcNow;
        var card = new StudyCard
        {
            Id = Guid.NewGuid(),
            StudyTrackId = track.Id,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = CardStatus.ToDo,
            Priority = request.Priority,
            CategoryId = request.CategoryId,
            DueDate = request.DueDate,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _cards.AddAsync(card, cancellationToken);
        await _cards.SaveChangesAsync(cancellationToken);

        var created = await _cards.GetByIdAsync(card.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Study card not found.");

        return Map(created);
    }

    public async Task<CardResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var card = await _cards.GetByIdAsync(id, _currentUser.UserId, cancellationToken);
        if (card is null)
            throw new NotFoundException("Study card not found.");

        return Map(card);
    }

    public async Task<CardResponse> UpdateAsync(Guid id, UpdateCardRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new AppValidationException("Title is required.");

        var userId = _currentUser.UserId;
        var card = await _cards.GetByIdAsync(id, userId, cancellationToken);
        if (card is null)
            throw new NotFoundException("Study card not found.");

        if (request.CategoryId.HasValue)
        {
            var category = await _categories.GetByIdForUserAsync(request.CategoryId.Value, userId, cancellationToken);
            if (category is null)
                throw new AppValidationException("Category not found.");
        }

        card.UpdateDetails(
            request.Title.Trim(),
            request.Description?.Trim(),
            request.Priority,
            request.CategoryId,
            request.DueDate);

        await _cards.SaveChangesAsync(cancellationToken);

        var updated = await _cards.GetByIdAsync(id, userId, cancellationToken)
            ?? throw new NotFoundException("Study card not found.");

        return Map(updated);
    }

    public async Task<CardResponse> PatchStatusAsync(Guid id, PatchCardStatusRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        var card = await _cards.GetByIdAsync(id, userId, cancellationToken);
        if (card is null)
            throw new NotFoundException("Study card not found.");

        card.UpdateStatus(request.Status);

        await _cards.SaveChangesAsync(cancellationToken);

        var updated = await _cards.GetByIdAsync(id, userId, cancellationToken)
            ?? throw new NotFoundException("Study card not found.");

        return Map(updated);
    }

    private static CardResponse Map(StudyCard c) =>
        new()
        {
            Id = c.Id,
            StudyTrackId = c.StudyTrackId,
            Title = c.Title,
            Description = c.Description,
            Status = c.Status,
            Priority = c.Priority,
            CategoryId = c.CategoryId,
            CategoryName = c.Category?.Name,
            DueDate = c.DueDate,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        };
}
