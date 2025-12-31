using TwoWheelerTaxi.Application.DTOs.Booking;
using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.DTOs.Commuter;
using TwoWheelerTaxi.Application.DTOs.Rider;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Domain.Enums;
using TwoWheelerTaxi.Domain.ValueObjects;

namespace TwoWheelerTaxi.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ICommuterRepository _commuterRepository;
    private readonly IRiderRepository _riderRepository;
    private readonly IMapService _mapService;
    private readonly IPricingService _pricingService;
    private readonly IPaymentService _paymentService;

    public BookingService(
        IBookingRepository bookingRepository,
        ICommuterRepository commuterRepository,
        IRiderRepository riderRepository,
        IMapService mapService,
        IPricingService pricingService,
        IPaymentService paymentService)
    {
        _bookingRepository = bookingRepository;
        _commuterRepository = commuterRepository;
        _riderRepository = riderRepository;
        _mapService = mapService;
        _pricingService = pricingService;
        _paymentService = paymentService;
    }

    public async Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request)
    {
        // Verify commuter exists
        var commuter = await _commuterRepository.GetByIdAsync(request.CommuterId);

        if (commuter == null)
        {
            throw new ArgumentException("Commuter not found");
        }

        // Calculate distance
        var sourceCoords = new Coordinates(request.Source.Latitude, request.Source.Longitude);
        var destCoords = new Coordinates(request.Destination.Latitude, request.Destination.Longitude);
        var distanceKm = await _mapService.CalculateDistanceAsync(sourceCoords, destCoords);

        // Calculate fare
        var estimatedFare = await _pricingService.CalculateFareAsync(distanceKm);

        // Find available rider (Phase 1: just get first approved rider)
        var rider = await _riderRepository.GetFirstApprovedRiderAsync();

        // Create booking
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            CommuterId = request.CommuterId,
            RiderId = rider?.Id,
            SourceAddress = request.Source.Address,
            SourceLatitude = request.Source.Latitude,
            SourceLongitude = request.Source.Longitude,
            DestinationAddress = request.Destination.Address,
            DestinationLatitude = request.Destination.Latitude,
            DestinationLongitude = request.Destination.Longitude,
            DistanceKm = distanceKm,
            EstimatedFare = estimatedFare,
            Status = rider != null ? BookingStatus.Assigned : BookingStatus.Requested,
            RequestedAt = DateTime.UtcNow,
            AssignedAt = rider != null ? DateTime.UtcNow : null,
            CreatedAt = DateTime.UtcNow
        };

        await _bookingRepository.AddAsync(booking);

        return await GetBookingResponseAsync(booking.Id);
    }

    public async Task<BookingResponse?> GetBookingByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id);
        return booking == null ? null : MapToResponse(booking);
    }

    public async Task<BookingStatusUpdateResponse?> UpdateBookingStatusAsync(Guid id, UpdateBookingStatusRequest request)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            return null;
        }

        if (!Enum.TryParse<BookingStatus>(request.Status, true, out var newStatus))
        {
            throw new ArgumentException($"Invalid status: {request.Status}");
        }

        // Validate status transition
        if (!IsValidStatusTransition(booking.Status, newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot transition from {booking.Status} to {newStatus}");
        }

        // Update status and timestamps
        booking.Status = newStatus;
        booking.UpdatedAt = DateTime.UtcNow;

        switch (newStatus)
        {
            case BookingStatus.Accepted:
                booking.AcceptedAt = DateTime.UtcNow;
                break;
            case BookingStatus.InProgress:
                booking.StartedAt = DateTime.UtcNow;
                break;
            case BookingStatus.Completed:
                booking.CompletedAt = DateTime.UtcNow;
                booking.FinalFare = booking.EstimatedFare; // For Phase 1, final = estimated
                // Process payment
                await _paymentService.ProcessPaymentAsync(booking.Id, booking.FinalFare.Value);
                break;
            case BookingStatus.Cancelled:
                booking.CancelledAt = DateTime.UtcNow;
                booking.CancellationReason = request.Reason;
                break;
        }

        await _bookingRepository.UpdateAsync(booking);

        return new BookingStatusUpdateResponse
        {
            Id = booking.Id,
            Status = booking.Status.ToString(),
            CompletedAt = booking.CompletedAt,
            FinalFare = booking.FinalFare
        };
    }

    private static bool IsValidStatusTransition(BookingStatus current, BookingStatus next)
    {
        return (current, next) switch
        {
            (BookingStatus.Requested, BookingStatus.Assigned) => true,
            (BookingStatus.Requested, BookingStatus.Cancelled) => true,
            (BookingStatus.Assigned, BookingStatus.Accepted) => true,
            (BookingStatus.Assigned, BookingStatus.Rejected) => true,
            (BookingStatus.Assigned, BookingStatus.Cancelled) => true,
            (BookingStatus.Accepted, BookingStatus.InProgress) => true,
            (BookingStatus.Accepted, BookingStatus.Cancelled) => true,
            (BookingStatus.InProgress, BookingStatus.Completed) => true,
            _ => false
        };
    }

    private async Task<BookingResponse> GetBookingResponseAsync(Guid bookingId)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(bookingId);
        return MapToResponse(booking!);
    }

    private static BookingResponse MapToResponse(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            CommuterId = booking.CommuterId,
            RiderId = booking.RiderId,
            Source = new LocationDto
            {
                Address = booking.SourceAddress,
                Latitude = booking.SourceLatitude,
                Longitude = booking.SourceLongitude
            },
            Destination = new LocationDto
            {
                Address = booking.DestinationAddress,
                Latitude = booking.DestinationLatitude,
                Longitude = booking.DestinationLongitude
            },
            DistanceKm = booking.DistanceKm,
            EstimatedFare = booking.EstimatedFare,
            FinalFare = booking.FinalFare,
            Status = booking.Status.ToString(),
            RequestedAt = booking.RequestedAt,
            AssignedAt = booking.AssignedAt,
            AcceptedAt = booking.AcceptedAt,
            StartedAt = booking.StartedAt,
            CompletedAt = booking.CompletedAt,
            Commuter = new CommuterSummaryResponse
            {
                Id = booking.Commuter.Id,
                Name = booking.Commuter.Name,
                Phone = booking.Commuter.Phone
            },
            Rider = booking.Rider != null ? new RiderSummaryResponse
            {
                Id = booking.Rider.Id,
                Name = booking.Rider.Name,
                Phone = booking.Rider.Phone
            } : null
        };
    }
}
