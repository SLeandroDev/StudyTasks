using Microsoft.Extensions.DependencyInjection;
using StudyTasks.Application.Auth;
using StudyTasks.Application.Cards;
using StudyTasks.Application.Categories;
using StudyTasks.Application.Tracks;

namespace StudyTasks.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IStudyTrackService, StudyTrackService>();
        services.AddScoped<IStudyCardService, StudyCardService>();
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
