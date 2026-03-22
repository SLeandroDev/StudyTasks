using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using StudyTasks.Application.Abstractions;

namespace StudyTasks.Infrastructure.Security;

public sealed class CurrentUserService : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var id = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out var guid))
                throw new InvalidOperationException("Authenticated user id is not available.");

            return guid;
        }
    }
}
