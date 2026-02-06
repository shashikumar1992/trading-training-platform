using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingPlatform.Domain.Entities;

namespace TradingPlatform.Infrastructure.Data.Configurations;

public class UserProgressConfiguration : IEntityTypeConfiguration<UserProgress>
{
    public void Configure(EntityTypeBuilder<UserProgress> builder)
    {
        builder.ToTable("UserProgress");

        builder.HasKey(up => up.Id);

        builder.HasIndex(up => new { up.UserId, up.LessonId })
            .IsUnique();

        builder.HasOne(up => up.User)
            .WithMany(u => u.Progress)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(up => up.Lesson)
            .WithMany(l => l.UserProgress)
            .HasForeignKey(up => up.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
