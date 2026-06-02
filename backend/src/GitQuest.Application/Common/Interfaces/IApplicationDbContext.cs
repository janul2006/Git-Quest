using GitQuest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GitQuest.Application.Common.Interfaces;

/// <summary>
/// Provides the Application layer with access to persisted aggregate state.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<SkillNode> SkillNodes { get; }

    DbSet<SkillDependency> SkillDependencies { get; }

    DbSet<UserSkillProgress> UserSkillProgress { get; }

    DbSet<XpLog> XpLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
