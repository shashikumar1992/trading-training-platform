using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingPlatform.Domain.Entities;

namespace TradingPlatform.Infrastructure.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount)
            .HasPrecision(10, 2);

        builder.Property(p => p.DiscountAmount)
            .HasPrecision(10, 2);

        builder.Property(p => p.PaymentMethod)
            .HasMaxLength(50);

        builder.Property(p => p.TransactionId)
            .HasMaxLength(255);

        builder.HasIndex(p => p.TransactionId)
            .IsUnique();

        builder.Property(p => p.RazorpayOrderId)
            .HasMaxLength(255);

        builder.Property(p => p.RazorpayPaymentId)
            .HasMaxLength(255);

        builder.Property(p => p.CouponCode)
            .HasMaxLength(50);

        builder.HasOne(p => p.User)
            .WithMany(u => u.Payments)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Course)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.CourseId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
