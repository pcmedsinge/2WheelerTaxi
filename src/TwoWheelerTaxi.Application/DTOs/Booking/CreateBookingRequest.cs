using TwoWheelerTaxi.Application.DTOs.Common;

namespace TwoWheelerTaxi.Application.DTOs.Booking;

public class CreateBookingRequest
{
    public Guid CommuterId { get; set; }
    public LocationDto Source { get; set; } = null!;
    public LocationDto Destination { get; set; } = null!;
}
