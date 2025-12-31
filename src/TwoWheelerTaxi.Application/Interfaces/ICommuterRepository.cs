using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface ICommuterRepository
{
    Task<Commuter> AddAsync(Commuter commuter);
    Task<Commuter?> GetByIdAsync(Guid id);
}
