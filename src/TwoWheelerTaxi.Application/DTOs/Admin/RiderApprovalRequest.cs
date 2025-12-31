namespace TwoWheelerTaxi.Application.DTOs.Admin;

public class RejectRiderRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class PendingRidersResponse
{
    public List<PendingRiderItem> Riders { get; set; } = new();
    public int TotalCount { get; set; }
}

public class PendingRiderItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RiderApprovalResponse
{
    public Guid Id { get; set; }
    public string ApprovalStatus { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
}
