using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking> AddAsync(Booking booking);
    Task<Booking?> GetByIdAsync(Guid id);
    Task<Booking?> GetByIdWithDetailsAsync(Guid id);
    Task UpdateAsync(Booking booking);
}
