using TwoWheelerTaxi.Application.DTOs.Rider;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Application.Services;

public class RiderService : IRiderService
{
    private readonly IRiderRepository _riderRepository;

    public RiderService(IRiderRepository riderRepository)
    {
        _riderRepository = riderRepository;
    }

    public async Task<RiderResponse> CreateRiderAsync(CreateRiderRequest request)
    {
        var rider = new Rider
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email,
            ApprovalStatus = ApprovalStatus.Pending,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _riderRepository.AddAsync(rider);

        return MapToResponse(rider);
    }

    public async Task<RiderResponse?> GetRiderByIdAsync(Guid id)
    {
        var rider = await _riderRepository.GetByIdAsync(id);
        return rider == null ? null : MapToResponse(rider);
    }

    private static RiderResponse MapToResponse(Rider rider)
    {
        return new RiderResponse
        {
            Id = rider.Id,
            Name = rider.Name,
            Phone = rider.Phone,
            Email = rider.Email,
            ApprovalStatus = rider.ApprovalStatus.ToString(),
            RejectionReason = rider.RejectionReason,
            CreatedAt = rider.CreatedAt
        };
    }
}
