using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Cards;

public sealed class UpdateCardRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CardPriority Priority { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime? DueDate { get; set; }
}
