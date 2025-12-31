using Microsoft.AspNetCore.Mvc;
using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.DTOs.Commuter;
using TwoWheelerTaxi.Application.Interfaces;

namespace TwoWheelerTaxi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommutersController : ControllerBase
{
    private readonly ICommuterService _commuterService;

    public CommutersController(ICommuterService commuterService)
    {
        _commuterService = commuterService;
    }

    /// <summary>
    /// Register a new commuter
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CommuterResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterCommuter([FromBody] CreateCommuterRequest request)
    {
        try
        {
            var response = await _commuterService.CreateCommuterAsync(request);
            return CreatedAtAction(nameof(GetCommuter), new { id = response.Id }, 
                ApiResponse<CommuterResponse>.SuccessResponse(response, "Commuter registered successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
        }
    }

    /// <summary>
    /// Get commuter by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CommuterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCommuter(Guid id)
    {
        var response = await _commuterService.GetCommuterByIdAsync(id);

        if (response == null)
        {
            return NotFound(ApiResponse<string>.FailureResponse("Commuter not found"));
        }

        return Ok(ApiResponse<CommuterResponse>.SuccessResponse(response));
    }
}
