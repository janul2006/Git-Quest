using GitQuest.Application.Skills.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace GitQuest.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<ISkillGraphValidator, SkillGraphValidator>();

        return services;
    }
}
