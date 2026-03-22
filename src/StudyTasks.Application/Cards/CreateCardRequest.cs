using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Cards;

public sealed class CreateCardRequest
{
    public Guid StudyTrackId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CardPriority Priority { get; set; } = CardPriority.Medium;
    public Guid? CategoryId { get; set; }
    public DateTime? DueDate { get; set; }
}
