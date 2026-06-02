using System.Reflection;
using GitQuest.Application.Skills.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace GitQuest.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddSingleton<ISkillGraphValidator, SkillGraphValidator>();

        return services;
    }
}
