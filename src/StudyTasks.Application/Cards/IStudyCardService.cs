using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Cards;

public interface IStudyCardService
{
    Task<IReadOnlyList<CardResponse>> ListAsync(
        Guid? studyTrackId,
        CardStatus? status,
        Guid? categoryId,
        CancellationToken cancellationToken = default);

    Task<CardResponse> CreateAsync(CreateCardRequest request, CancellationToken cancellationToken = default);
    Task<CardResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CardResponse> UpdateAsync(Guid id, UpdateCardRequest request, CancellationToken cancellationToken = default);
    Task<CardResponse> PatchStatusAsync(Guid id, PatchCardStatusRequest request, CancellationToken cancellationToken = default);
}
