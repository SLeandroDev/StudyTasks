using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Cards;

public sealed class CardResponse
{
    public Guid Id { get; set; }
    public Guid StudyTrackId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CardStatus Status { get; set; }
    public CardPriority Priority { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
