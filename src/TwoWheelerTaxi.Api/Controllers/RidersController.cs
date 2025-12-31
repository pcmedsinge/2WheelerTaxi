using Microsoft.AspNetCore.Mvc;
using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.DTOs.Rider;
using TwoWheelerTaxi.Application.Interfaces;

namespace TwoWheelerTaxi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RidersController : ControllerBase
{
    private readonly IRiderService _riderService;

    public RidersController(IRiderService riderService)
    {
        _riderService = riderService;
    }

    /// <summary>
    /// Register a new rider
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RiderResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterRider([FromBody] CreateRiderRequest request)
    {
        try
        {
            var response = await _riderService.CreateRiderAsync(request);
            return CreatedAtAction(nameof(GetRider), new { id = response.Id }, 
                ApiResponse<RiderResponse>.SuccessResponse(response, "Rider registered successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
        }
    }

    /// <summary>
    /// Get rider by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<RiderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRider(Guid id)
    {
        var response = await _riderService.GetRiderByIdAsync(id);

        if (response == null)
        {
            return NotFound(ApiResponse<string>.FailureResponse("Rider not found"));
        }

        return Ok(ApiResponse<RiderResponse>.SuccessResponse(response));
    }
}
