using TwoWheelerTaxi.Application.DTOs.Admin;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Application.Services;

public class AdminService : IAdminService
{
    private readonly IRiderRepository _riderRepository;

    public AdminService(IRiderRepository riderRepository)
    {
        _riderRepository = riderRepository;
    }

    public async Task<PendingRidersResponse> GetPendingRidersAsync()
    {
        var pendingRiders = await _riderRepository.GetByApprovalStatusAsync(ApprovalStatus.Pending);

        var items = pendingRiders
            .OrderBy(r => r.CreatedAt)
            .Select(r => new PendingRiderItem
            {
                Id = r.Id,
                Name = r.Name,
                Phone = r.Phone,
                Email = r.Email,
                CreatedAt = r.CreatedAt
            })
            .ToList();

        return new PendingRidersResponse
        {
            Riders = items,
            TotalCount = items.Count
        };
    }

    public async Task<RiderApprovalResponse?> ApproveRiderAsync(Guid riderId)
    {
        var rider = await _riderRepository.GetByIdAsync(riderId);

        if (rider == null)
        {
            return null;
        }

        rider.ApprovalStatus = ApprovalStatus.Approved;
        rider.RejectionReason = null;
        rider.UpdatedAt = DateTime.UtcNow;

        await _riderRepository.UpdateAsync(rider);

        return new RiderApprovalResponse
        {
            Id = rider.Id,
            ApprovalStatus = rider.ApprovalStatus.ToString()
        };
    }

    public async Task<RiderApprovalResponse?> RejectRiderAsync(Guid riderId, string reason)
    {
        var rider = await _riderRepository.GetByIdAsync(riderId);

        if (rider == null)
        {
            return null;
        }

        rider.ApprovalStatus = ApprovalStatus.Rejected;
        rider.RejectionReason = reason;
        rider.UpdatedAt = DateTime.UtcNow;

        await _riderRepository.UpdateAsync(rider);

        return new RiderApprovalResponse
        {
            Id = rider.Id,
            ApprovalStatus = rider.ApprovalStatus.ToString(),
            RejectionReason = rider.RejectionReason
        };
    }
}
