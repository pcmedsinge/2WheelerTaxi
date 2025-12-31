namespace TwoWheelerTaxi.Application.DTOs.Booking;

public class UpdateBookingStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
