using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingPlatform.Domain.Entities;

namespace TradingPlatform.Infrastructure.Data.Configurations;

public class VirtualTradingPortfolioConfiguration : IEntityTypeConfiguration<VirtualTradingPortfolio>
{
    public void Configure(EntityTypeBuilder<VirtualTradingPortfolio> builder)
    {
        builder.ToTable("VirtualTradingPortfolios");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.InitialBalance)
            .HasPrecision(15, 2);

        builder.Property(p => p.CurrentBalance)
            .HasPrecision(15, 2);

        builder.Property(p => p.TotalInvested)
            .HasPrecision(15, 2);

        builder.Property(p => p.TotalProfitLoss)
            .HasPrecision(15, 2);

        builder.HasMany(p => p.Trades)
            .WithOne(t => t.Portfolio)
            .HasForeignKey(t => t.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Holdings)
            .WithOne(h => h.Portfolio)
            .HasForeignKey(h => h.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class VirtualTradeConfiguration : IEntityTypeConfiguration<VirtualTrade>
{
    public void Configure(EntityTypeBuilder<VirtualTrade> builder)
    {
        builder.ToTable("VirtualTrades");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Symbol)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.CompanyName)
            .HasMaxLength(255);

        builder.Property(t => t.Price)
            .HasPrecision(10, 2);

        builder.Property(t => t.TotalAmount)
            .HasPrecision(15, 2);
    }
}

public class PortfolioHoldingConfiguration : IEntityTypeConfiguration<PortfolioHolding>
{
    public void Configure(EntityTypeBuilder<PortfolioHolding> builder)
    {
        builder.ToTable("PortfolioHoldings");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Symbol)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(h => h.CompanyName)
            .HasMaxLength(255);

        builder.Property(h => h.AveragePrice)
            .HasPrecision(10, 2);

        builder.Property(h => h.CurrentPrice)
            .HasPrecision(10, 2);

        builder.Property(h => h.InvestedAmount)
            .HasPrecision(15, 2);

        builder.Property(h => h.CurrentValue)
            .HasPrecision(15, 2);

        builder.Property(h => h.ProfitLoss)
            .HasPrecision(15, 2);

        builder.Property(h => h.ProfitLossPercentage)
            .HasPrecision(10, 2);

        builder.HasIndex(h => new { h.PortfolioId, h.Symbol })
            .IsUnique();
    }
}
