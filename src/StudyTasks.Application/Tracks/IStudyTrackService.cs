namespace StudyTasks.Application.Tracks;

public interface IStudyTrackService
{
    Task<IReadOnlyList<TrackResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<TrackResponse> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken = default);
    Task<TrackResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TrackResponse> UpdateAsync(Guid id, UpdateTrackRequest request, CancellationToken cancellationToken = default);
}
