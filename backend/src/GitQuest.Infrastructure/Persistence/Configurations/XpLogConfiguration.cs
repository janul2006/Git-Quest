using GitQuest.Domain.Entities;
using GitQuest.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GitQuest.Infrastructure.Persistence.Configurations;

public sealed class XpLogConfiguration : IEntityTypeConfiguration<XpLog>
{
    public void Configure(EntityTypeBuilder<XpLog> builder)
    {
        builder.ToTable("XpLogs");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.Amount)
            .IsRequired();

        builder.Property(log => log.Source)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(log => log.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone");

        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(log => log.UserId);
        builder.HasIndex(log => log.CreatedAt);
        builder.HasIndex(log => log.Source);
    }
}
