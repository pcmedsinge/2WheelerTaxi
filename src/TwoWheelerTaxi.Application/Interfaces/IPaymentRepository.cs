using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IPaymentRepository
{
    Task<Payment> AddAsync(Payment payment);
    Task<Payment?> GetByBookingIdAsync(Guid bookingId);
}
