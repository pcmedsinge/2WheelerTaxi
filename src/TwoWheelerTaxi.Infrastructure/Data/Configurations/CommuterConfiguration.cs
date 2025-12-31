using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Infrastructure.Data.Configurations;

public class CommuterConfiguration : IEntityTypeConfiguration<Commuter>
{
    public void Configure(EntityTypeBuilder<Commuter> builder)
    {
        builder.ToTable("Commuters");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Phone)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(c => c.Email)
            .HasMaxLength(100);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        // Unique constraint on Phone
        builder.HasIndex(c => c.Phone)
            .IsUnique();

        builder.HasIndex(c => c.IsActive);
    }
}
