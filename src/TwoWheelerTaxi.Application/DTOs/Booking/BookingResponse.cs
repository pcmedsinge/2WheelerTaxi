using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.DTOs.Commuter;
using TwoWheelerTaxi.Application.DTOs.Rider;

namespace TwoWheelerTaxi.Application.DTOs.Booking;

public class BookingResponse
{
    public Guid Id { get; set; }
    public Guid CommuterId { get; set; }
    public Guid? RiderId { get; set; }
    public LocationDto Source { get; set; } = null!;
    public LocationDto Destination { get; set; } = null!;
    public decimal DistanceKm { get; set; }
    public decimal EstimatedFare { get; set; }
    public decimal? FinalFare { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public CommuterSummaryResponse? Commuter { get; set; }
    public RiderSummaryResponse? Rider { get; set; }
}

public class BookingStatusUpdateResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
    public decimal? FinalFare { get; set; }
}
