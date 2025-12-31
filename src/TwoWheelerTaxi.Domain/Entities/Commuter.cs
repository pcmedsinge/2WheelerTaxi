namespace TwoWheelerTaxi.Domain.Entities;

/// <summary>
/// Represents a commuter (customer) who books rides.
/// </summary>
public class Commuter : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    // Future fields (Phase 2+):
    // public string? ProfilePhotoUrl { get; set; }
    // public decimal AverageRating { get; set; }
    // public int TotalRides { get; set; }
}
