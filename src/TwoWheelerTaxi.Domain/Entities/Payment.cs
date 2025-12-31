using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Domain.Entities;

/// <summary>
/// Represents a payment for a completed ride.
/// </summary>
public class Payment : BaseEntity
{
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionId { get; set; }
    public DateTime? ProcessedAt { get; set; }

    // Navigation property
    public Booking Booking { get; set; } = null!;
}
