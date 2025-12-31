using TwoWheelerTaxi.Application.DTOs.Commuter;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Application.Services;

public class CommuterService : ICommuterService
{
    private readonly ICommuterRepository _commuterRepository;

    public CommuterService(ICommuterRepository commuterRepository)
    {
        _commuterRepository = commuterRepository;
    }

    public async Task<CommuterResponse> CreateCommuterAsync(CreateCommuterRequest request)
    {
        var commuter = new Commuter
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _commuterRepository.AddAsync(commuter);

        return MapToResponse(commuter);
    }

    public async Task<CommuterResponse?> GetCommuterByIdAsync(Guid id)
    {
        var commuter = await _commuterRepository.GetByIdAsync(id);
        return commuter == null ? null : MapToResponse(commuter);
    }

    private static CommuterResponse MapToResponse(Commuter commuter)
    {
        return new CommuterResponse
        {
            Id = commuter.Id,
            Name = commuter.Name,
            Phone = commuter.Phone,
            Email = commuter.Email,
            CreatedAt = commuter.CreatedAt
        };
    }
}
