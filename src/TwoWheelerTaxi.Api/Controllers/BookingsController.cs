using Microsoft.AspNetCore.Mvc;
using TwoWheelerTaxi.Application.DTOs.Booking;
using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.Interfaces;

namespace TwoWheelerTaxi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Create a new booking request
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookingResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest request)
    {
        try
        {
            var response = await _bookingService.CreateBookingAsync(request);
            return CreatedAtAction(nameof(GetBooking), new { id = response.Id }, 
                ApiResponse<BookingResponse>.SuccessResponse(response, "Booking created successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
        }
    }

    /// <summary>
    /// Get booking by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BookingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBooking(Guid id)
    {
        var response = await _bookingService.GetBookingByIdAsync(id);

        if (response == null)
        {
            return NotFound(ApiResponse<string>.FailureResponse("Booking not found"));
        }

        return Ok(ApiResponse<BookingResponse>.SuccessResponse(response));
    }

    /// <summary>
    /// Update booking status (accept, start ride, complete, cancel)
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<BookingStatusUpdateResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBookingStatus(Guid id, [FromBody] UpdateBookingStatusRequest request)
    {
        try
        {
            var response = await _bookingService.UpdateBookingStatusAsync(id, request);

            if (response == null)
            {
                return NotFound(ApiResponse<string>.FailureResponse("Booking not found"));
            }

            return Ok(ApiResponse<BookingStatusUpdateResponse>.SuccessResponse(response, "Booking status updated successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
        }
    }
}
