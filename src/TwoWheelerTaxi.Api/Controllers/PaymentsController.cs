using Microsoft.AspNetCore.Mvc;
using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.DTOs.Payment;
using TwoWheelerTaxi.Application.Interfaces;

namespace TwoWheelerTaxi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Get payment by booking ID
    /// </summary>
    [HttpGet("booking/{bookingId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentByBookingId(Guid bookingId)
    {
        var response = await _paymentService.GetPaymentByBookingIdAsync(bookingId);

        if (response == null)
        {
            return NotFound(ApiResponse<string>.FailureResponse("Payment not found for this booking"));
        }

        return Ok(ApiResponse<PaymentResponse>.SuccessResponse(response));
    }
}
