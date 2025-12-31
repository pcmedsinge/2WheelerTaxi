namespace TwoWheelerTaxi.Domain.Enums;

/// <summary>
/// Represents the status of a payment transaction.
/// </summary>
public enum PaymentStatus
{
    /// <summary>
    /// Payment is pending processing.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Payment was processed successfully.
    /// </summary>
    Success = 1,

    /// <summary>
    /// Payment processing failed.
    /// </summary>
    Failed = 2
}
