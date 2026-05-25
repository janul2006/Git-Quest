using Microsoft.Extensions.DependencyInjection;

namespace GitQuest.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
