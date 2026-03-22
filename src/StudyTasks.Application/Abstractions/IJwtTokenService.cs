using StudyTasks.Domain.Entities;

namespace StudyTasks.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
