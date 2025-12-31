using TwoWheelerTaxi.Application.DTOs.Commuter;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface ICommuterService
{
    Task<CommuterResponse> CreateCommuterAsync(CreateCommuterRequest request);
    Task<CommuterResponse?> GetCommuterByIdAsync(Guid id);
}
