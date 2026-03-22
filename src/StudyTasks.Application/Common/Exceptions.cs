namespace StudyTasks.Application.Common;

public sealed class AppValidationException : Exception
{
    public AppValidationException(string message) : base(message) { }
}

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public sealed class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
