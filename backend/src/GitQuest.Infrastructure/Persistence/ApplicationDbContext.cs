using GitQuest.Application.Skills.Validation;
using GitQuest.Application.Common.Interfaces;
using GitQuest.Domain.Entities;
using GitQuest.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GitQuest.Infrastructure.Persistence;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ISkillGraphValidator skillGraphValidator)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
    , IApplicationDbContext
{
    public DbSet<SkillNode> SkillNodes => Set<SkillNode>();

    public DbSet<SkillDependency> SkillDependencies => Set<SkillDependency>();

    public DbSet<UserSkillProgress> UserSkillProgress => Set<UserSkillProgress>();

    public DbSet<XpLog> XpLogs => Set<XpLog>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateSkillGraphAsync(CancellationToken.None).GetAwaiter().GetResult();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        await ValidateSkillGraphAsync(cancellationToken);

        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private async Task ValidateSkillGraphAsync(CancellationToken cancellationToken)
    {
        var dependencyEntries = ChangeTracker
            .Entries<SkillDependency>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToArray();

        if (dependencyEntries.Length == 0)
        {
            return;
        }

        var dependencies = await SkillDependencies
            .AsNoTracking()
            .Select(dependency => new SkillDependencyEdge(
                dependency.ParentSkillId,
                dependency.ChildSkillId))
            .ToListAsync(cancellationToken);

        foreach (var entry in dependencyEntries)
        {
            ApplyPendingDependencyChange(dependencies, entry);
        }

        skillGraphValidator.EnsureAcyclic(dependencies);
    }

    private static void ApplyPendingDependencyChange(
        ICollection<SkillDependencyEdge> dependencies,
        EntityEntry<SkillDependency> entry)
    {
        var edge = new SkillDependencyEdge(
            entry.Entity.ParentSkillId,
            entry.Entity.ChildSkillId);

        if (entry.State is EntityState.Deleted or EntityState.Modified)
        {
            dependencies.Remove(edge);
        }

        if (entry.State is EntityState.Added or EntityState.Modified)
        {
            dependencies.Add(edge);
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
