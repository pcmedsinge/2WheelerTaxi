namespace TwoWheelerTaxi.Domain.Enums;

/// <summary>
/// Represents the current status of a booking throughout its lifecycle.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking has been requested by commuter, awaiting rider assignment.
    /// </summary>
    Requested = 0,

    /// <summary>
    /// A rider has been assigned by the system.
    /// </summary>
    Assigned = 1,

    /// <summary>
    /// Rider has accepted the booking.
    /// </summary>
    Accepted = 2,

    /// <summary>
    /// Ride is in progress (commuter picked up).
    /// </summary>
    InProgress = 3,

    /// <summary>
    /// Ride has been completed successfully.
    /// </summary>
    Completed = 4,

    /// <summary>
    /// Rider rejected the assigned booking.
    /// </summary>
    Rejected = 5,

    /// <summary>
    /// Booking was cancelled by commuter or system.
    /// </summary>
    Cancelled = 6
}
