namespace StudyTasks.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<StudyTrack> StudyTracks { get; set; } = new List<StudyTrack>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
}
