using TwoWheelerTaxi.Application.DTOs.Admin;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IAdminService
{
    Task<PendingRidersResponse> GetPendingRidersAsync();
    Task<RiderApprovalResponse?> ApproveRiderAsync(Guid riderId);
    Task<RiderApprovalResponse?> RejectRiderAsync(Guid riderId, string reason);
}
