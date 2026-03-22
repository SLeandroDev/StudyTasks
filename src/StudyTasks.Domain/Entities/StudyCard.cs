using StudyTasks.Domain.Enums;

namespace StudyTasks.Domain.Entities;

public class StudyCard
{
    public Guid Id { get; set; }
    public Guid StudyTrackId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CardStatus Status { get; set; }
    public CardPriority Priority { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public StudyTrack StudyTrack { get; set; } = null!;
    public Category? Category { get; set; }
    public ICollection<ChecklistItem> ChecklistItems { get; set; } = new List<ChecklistItem>();

    public void UpdateStatus(CardStatus newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string title,
        string? description,
        CardPriority priority,
        Guid? categoryId,
        DateTime? dueDate)
    {
        Title = title;
        Description = description;
        Priority = priority;
        CategoryId = categoryId;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }
}
