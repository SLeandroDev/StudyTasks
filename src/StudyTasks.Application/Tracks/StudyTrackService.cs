using StudyTasks.Application.Abstractions;
using StudyTasks.Application.Common;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Application.Tracks;

public sealed class StudyTrackService : IStudyTrackService
{
    private readonly IStudyTrackRepository _tracks;
    private readonly ICurrentUser _currentUser;

    public StudyTrackService(IStudyTrackRepository tracks, ICurrentUser currentUser)
    {
        _tracks = tracks;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<TrackResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        var items = await _tracks.ListByUserAsync(userId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<TrackResponse> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new AppValidationException("Title is required.");

        var now = DateTime.UtcNow;
        var track = new StudyTrack
        {
            Id = Guid.NewGuid(),
            UserId = _currentUser.UserId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        await _tracks.AddAsync(track, cancellationToken);
        await _tracks.SaveChangesAsync(cancellationToken);

        return Map(track);
    }

    public async Task<TrackResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var track = await _tracks.GetByIdAsync(id, _currentUser.UserId, cancellationToken);
        if (track is null)
            throw new NotFoundException("Study track not found.");

        return Map(track);
    }

    public async Task<TrackResponse> UpdateAsync(Guid id, UpdateTrackRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new AppValidationException("Title is required.");

        var track = await _tracks.GetByIdAsync(id, _currentUser.UserId, cancellationToken);
        if (track is null)
            throw new NotFoundException("Study track not found.");

        track.Title = request.Title.Trim();
        track.Description = request.Description?.Trim();
        track.UpdatedAt = DateTime.UtcNow;

        await _tracks.SaveChangesAsync(cancellationToken);

        return Map(track);
    }

    private static TrackResponse Map(StudyTrack t) =>
        new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        };
}
