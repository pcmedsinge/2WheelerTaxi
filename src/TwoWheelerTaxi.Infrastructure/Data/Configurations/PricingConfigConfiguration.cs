using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Infrastructure.Data.Configurations;

public class PricingConfigConfiguration : IEntityTypeConfiguration<PricingConfig>
{
    public void Configure(EntityTypeBuilder<PricingConfig> builder)
    {
        builder.ToTable("PricingConfigs");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.BaseFare)
            .HasPrecision(10, 2);

        builder.Property(p => p.RatePerKm)
            .HasPrecision(10, 2);

        builder.Property(p => p.SurgeMultiplier)
            .HasPrecision(5, 2);

        // Index for active configs
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => new { p.IsActive, p.EffectiveFrom });
    }
}
