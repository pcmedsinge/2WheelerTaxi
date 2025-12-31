using TwoWheelerTaxi.Application.DTOs.Booking;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request);
    Task<BookingResponse?> GetBookingByIdAsync(Guid id);
    Task<BookingStatusUpdateResponse?> UpdateBookingStatusAsync(Guid id, UpdateBookingStatusRequest request);
}
