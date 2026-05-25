using Microsoft.EntityFrameworkCore;

namespace GitQuest.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
}
