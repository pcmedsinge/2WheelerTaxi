using TwoWheelerTaxi.Application.DTOs.Rider;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IRiderService
{
    Task<RiderResponse> CreateRiderAsync(CreateRiderRequest request);
    Task<RiderResponse?> GetRiderByIdAsync(Guid id);
}
