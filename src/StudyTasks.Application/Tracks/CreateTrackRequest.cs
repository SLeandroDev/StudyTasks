namespace StudyTasks.Application.Tracks;

public sealed class CreateTrackRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
