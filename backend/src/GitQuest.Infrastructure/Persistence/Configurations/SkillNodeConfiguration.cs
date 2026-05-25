using GitQuest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GitQuest.Infrastructure.Persistence.Configurations;

public sealed class SkillNodeConfiguration : IEntityTypeConfiguration<SkillNode>
{
    public void Configure(EntityTypeBuilder<SkillNode> builder)
    {
        builder.ToTable("SkillNodes");

        builder.HasKey(skill => skill.Id);

        builder.Property(skill => skill.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(skill => skill.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(skill => skill.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(skill => skill.XpReward)
            .IsRequired();

        builder.Property(skill => skill.IsActive)
            .IsRequired();

        builder.HasIndex(skill => skill.Category);
        builder.HasIndex(skill => skill.IsActive);
        builder.HasIndex(skill => skill.Name).IsUnique();

        builder.HasData(
            new SkillNode
            {
                Id = SkillSeedIds.GitBasics,
                Name = "Git Basics",
                Description = "Understand repositories, commits, and working tree status.",
                Category = "Git",
                XpReward = 50,
                IsActive = true
            },
            new SkillNode
            {
                Id = SkillSeedIds.Branching,
                Name = "Branching",
                Description = "Create and switch branches for isolated work.",
                Category = "Git",
                XpReward = 75,
                IsActive = true
            },
            new SkillNode
            {
                Id = SkillSeedIds.PullRequests,
                Name = "Pull Requests",
                Description = "Open pull requests and prepare changes for review.",
                Category = "Collaboration",
                XpReward = 100,
                IsActive = true
            },
            new SkillNode
            {
                Id = SkillSeedIds.CodeReview,
                Name = "Code Review",
                Description = "Review changes and respond to feedback.",
                Category = "Collaboration",
                XpReward = 125,
                IsActive = true
            });
    }
}
