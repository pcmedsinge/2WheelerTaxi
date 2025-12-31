using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Domain.Entities;

/// <summary>
/// Represents a rider (service provider) who offers rides.
/// </summary>
public class Rider : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public string? RejectionReason { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    // Future fields (Phase 2+):
    // public string? VehicleNumber { get; set; }
    // public string? VehicleType { get; set; }
    // public string? VehicleModel { get; set; }
    // public string? LicenseNumber { get; set; }
    // public decimal? CurrentLatitude { get; set; }
    // public decimal? CurrentLongitude { get; set; }
    // public bool IsOnline { get; set; }
    // public decimal AverageRating { get; set; }
    // public int TotalRides { get; set; }
}
