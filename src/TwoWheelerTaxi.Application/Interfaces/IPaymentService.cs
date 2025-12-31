using TwoWheelerTaxi.Application.DTOs.Payment;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponse?> GetPaymentByBookingIdAsync(Guid bookingId);
    Task<PaymentResponse> ProcessPaymentAsync(Guid bookingId, decimal amount);
}
