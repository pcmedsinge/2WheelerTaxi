using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Infrastructure.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .ValueGeneratedOnAdd();

        // Source location
        builder.Property(b => b.SourceAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(b => b.SourceLatitude)
            .HasPrecision(10, 7);

        builder.Property(b => b.SourceLongitude)
            .HasPrecision(10, 7);

        // Destination location
        builder.Property(b => b.DestinationAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(b => b.DestinationLatitude)
            .HasPrecision(10, 7);

        builder.Property(b => b.DestinationLongitude)
            .HasPrecision(10, 7);

        // Ride details
        builder.Property(b => b.DistanceKm)
            .HasPrecision(10, 2);

        builder.Property(b => b.EstimatedFare)
            .HasPrecision(10, 2);

        builder.Property(b => b.FinalFare)
            .HasPrecision(10, 2);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(b => b.CancellationReason)
            .HasMaxLength(500);

        // Relationships
        builder.HasOne(b => b.Commuter)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.CommuterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Rider)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RiderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.CommuterId);
        builder.HasIndex(b => b.RiderId);
        builder.HasIndex(b => new { b.Status, b.RequestedAt });
    }
}
