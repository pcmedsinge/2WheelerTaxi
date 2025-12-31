using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Infrastructure.Data.Configurations;

public class RiderConfiguration : IEntityTypeConfiguration<Rider>
{
    public void Configure(EntityTypeBuilder<Rider> builder)
    {
        builder.ToTable("Riders");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Phone)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(r => r.Email)
            .HasMaxLength(100);

        builder.Property(r => r.ApprovalStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(r => r.RejectionReason)
            .HasMaxLength(500);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        // Unique constraint on Phone
        builder.HasIndex(r => r.Phone)
            .IsUnique();

        // Index for frequently queried fields
        builder.HasIndex(r => r.ApprovalStatus);
        builder.HasIndex(r => r.IsActive);
    }
}
