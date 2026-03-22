using StudyTasks.Domain.Enums;

namespace StudyTasks.Application.Cards;

public sealed class PatchCardStatusRequest
{
    public CardStatus Status { get; set; }
}
