namespace StudyTasks.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
}
