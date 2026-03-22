namespace StudyTasks.Domain.Entities;

public class ChecklistItem
{
    public Guid Id { get; set; }
    public Guid StudyCardId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsDone { get; set; }

    public StudyCard StudyCard { get; set; } = null!;

    public void SetDone(bool done)
    {
        IsDone = done;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }
}
