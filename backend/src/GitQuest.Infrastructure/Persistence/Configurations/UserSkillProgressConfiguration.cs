using GitQuest.Domain.Entities;
using GitQuest.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GitQuest.Infrastructure.Persistence.Configurations;

public sealed class UserSkillProgressConfiguration : IEntityTypeConfiguration<UserSkillProgress>
{
    public void Configure(EntityTypeBuilder<UserSkillProgress> builder)
    {
        builder.ToTable("UserSkillProgress");

        builder.HasKey(progress => new
        {
            progress.UserId,
            progress.SkillId
        });

        builder.Property(progress => progress.IsUnlocked)
            .IsRequired();

        builder.Property(progress => progress.UnlockedAt)
            .HasColumnType("timestamp with time zone");

        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(progress => progress.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(progress => progress.Skill)
            .WithMany(skill => skill.UserProgress)
            .HasForeignKey(progress => progress.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(progress => progress.UserId);
        builder.HasIndex(progress => progress.SkillId);
        builder.HasIndex(progress => progress.IsUnlocked);
    }
}
