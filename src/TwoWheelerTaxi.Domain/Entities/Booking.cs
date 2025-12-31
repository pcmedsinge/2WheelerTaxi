using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Domain.Entities;

/// <summary>
/// Represents a ride booking from request to completion.
/// </summary>
public class Booking : BaseEntity
{
    // Foreign keys
    public Guid CommuterId { get; set; }
    public Guid? RiderId { get; set; }

    // Source location
    public string SourceAddress { get; set; } = string.Empty;
    public decimal SourceLatitude { get; set; }
    public decimal SourceLongitude { get; set; }

    // Destination location
    public string DestinationAddress { get; set; } = string.Empty;
    public decimal DestinationLatitude { get; set; }
    public decimal DestinationLongitude { get; set; }

    // Ride details
    public decimal DistanceKm { get; set; }
    public decimal EstimatedFare { get; set; }
    public decimal? FinalFare { get; set; }

    // Status and timestamps
    public BookingStatus Status { get; set; } = BookingStatus.Requested;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AssignedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }

    // Navigation properties
    public Commuter Commuter { get; set; } = null!;
    public Rider? Rider { get; set; }
    public Payment? Payment { get; set; }
}
