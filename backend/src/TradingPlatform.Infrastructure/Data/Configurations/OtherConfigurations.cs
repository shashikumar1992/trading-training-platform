using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingPlatform.Domain.Entities;

namespace TradingPlatform.Infrastructure.Data.Configurations;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quizzes");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Title).HasMaxLength(255);
        builder.Property(q => q.Questions).HasColumnType("json");
    }
}

public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
{
    public void Configure(EntityTypeBuilder<QuizAttempt> builder)
    {
        builder.ToTable("QuizAttempts");
        builder.HasKey(qa => qa.Id);
        builder.Property(qa => qa.Score).HasPrecision(5, 2);
        builder.Property(qa => qa.Answers).HasColumnType("json");

        builder.HasOne(qa => qa.User)
            .WithMany(u => u.QuizAttempts)
            .HasForeignKey(qa => qa.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(qa => qa.Quiz)
            .WithMany(q => q.Attempts)
            .HasForeignKey(qa => qa.QuizId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
{
    public void Configure(EntityTypeBuilder<Certificate> builder)
    {
        builder.ToTable("Certificates");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.CertificateNumber).IsRequired().HasMaxLength(100);
        builder.HasIndex(c => c.CertificateNumber).IsUnique();
        builder.Property(c => c.CertificateUrl).HasMaxLength(500);

        builder.HasOne(c => c.User)
            .WithMany(u => u.Certificates)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Course)
            .WithMany(co => co.Certificates)
            .HasForeignKey(c => c.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LiveClassConfiguration : IEntityTypeConfiguration<LiveClass>
{
    public void Configure(EntityTypeBuilder<LiveClass> builder)
    {
        builder.ToTable("LiveClasses");
        builder.HasKey(lc => lc.Id);
        builder.Property(lc => lc.Title).IsRequired().HasMaxLength(255);
        builder.Property(lc => lc.MeetingUrl).HasMaxLength(500);
        builder.Property(lc => lc.RecordingUrl).HasMaxLength(500);

        builder.HasOne(lc => lc.Course)
            .WithMany(c => c.LiveClasses)
            .HasForeignKey(lc => lc.CourseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(lc => lc.Instructor)
            .WithMany(u => u.InstructorClasses)
            .HasForeignKey(lc => lc.InstructorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ForumTopicConfiguration : IEntityTypeConfiguration<ForumTopic>
{
    public void Configure(EntityTypeBuilder<ForumTopic> builder)
    {
        builder.ToTable("ForumTopics");
        builder.HasKey(ft => ft.Id);
        builder.Property(ft => ft.Title).IsRequired().HasMaxLength(255);
        builder.Property(ft => ft.Category).HasMaxLength(100);

        builder.HasOne(ft => ft.User)
            .WithMany(u => u.ForumTopics)
            .HasForeignKey(ft => ft.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ft => ft.Replies)
            .WithOne(fr => fr.Topic)
            .HasForeignKey(fr => fr.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ForumReplyConfiguration : IEntityTypeConfiguration<ForumReply>
{
    public void Configure(EntityTypeBuilder<ForumReply> builder)
    {
        builder.ToTable("ForumReplies");
        builder.HasKey(fr => fr.Id);

        builder.HasOne(fr => fr.User)
            .WithMany(u => u.ForumReplies)
            .HasForeignKey(fr => fr.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Token).IsRequired().HasMaxLength(500);
        builder.HasIndex(rt => rt.Token).IsUnique();

        builder.HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Code).IsRequired().HasMaxLength(50);
        builder.HasIndex(c => c.Code).IsUnique();
        builder.Property(c => c.DiscountPercentage).HasPrecision(5, 2);
        builder.Property(c => c.MaxDiscountAmount).HasPrecision(10, 2);
        builder.Property(c => c.MinPurchaseAmount).HasPrecision(10, 2);
    }
}
