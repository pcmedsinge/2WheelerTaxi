namespace TwoWheelerTaxi.Domain.Enums;

/// <summary>
/// Represents the approval status of a rider's registration.
/// </summary>
public enum ApprovalStatus
{
    /// <summary>
    /// Registration is pending admin review.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Registration has been approved by admin.
    /// </summary>
    Approved = 1,

    /// <summary>
    /// Registration has been rejected by admin.
    /// </summary>
    Rejected = 2
}
