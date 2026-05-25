using GitQuest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GitQuest.Infrastructure.Persistence.Configurations;

public sealed class SkillDependencyConfiguration : IEntityTypeConfiguration<SkillDependency>
{
    public void Configure(EntityTypeBuilder<SkillDependency> builder)
    {
        builder.ToTable("SkillDependencies", table =>
            table.HasCheckConstraint(
                "CK_SkillDependencies_NoSelfDependency",
                "\"ParentSkillId\" <> \"ChildSkillId\""));

        builder.HasKey(dependency => new
        {
            dependency.ParentSkillId,
            dependency.ChildSkillId
        });

        builder
            .HasOne(dependency => dependency.ParentSkill)
            .WithMany(skill => skill.Unlocks)
            .HasForeignKey(dependency => dependency.ParentSkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(dependency => dependency.ChildSkill)
            .WithMany(skill => skill.Prerequisites)
            .HasForeignKey(dependency => dependency.ChildSkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(dependency => dependency.ParentSkillId);
        builder.HasIndex(dependency => dependency.ChildSkillId);

        builder.HasData(
            new SkillDependency
            {
                ParentSkillId = SkillSeedIds.GitBasics,
                ChildSkillId = SkillSeedIds.Branching
            },
            new SkillDependency
            {
                ParentSkillId = SkillSeedIds.Branching,
                ChildSkillId = SkillSeedIds.PullRequests
            },
            new SkillDependency
            {
                ParentSkillId = SkillSeedIds.PullRequests,
                ChildSkillId = SkillSeedIds.CodeReview
            });
    }
}
