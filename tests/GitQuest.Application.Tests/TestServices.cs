using AutoMapper;
using GitQuest.Application;
using GitQuest.Application.Skills.Validation;
using GitQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GitQuest.Application.Tests;

internal static class TestServices
{
    public static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options, new SkillGraphValidator());
    }

    public static IMapper CreateMapper()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();

        return services
            .BuildServiceProvider()
            .GetRequiredService<IMapper>();
    }
}
