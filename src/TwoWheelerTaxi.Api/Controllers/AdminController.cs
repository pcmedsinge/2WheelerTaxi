using Microsoft.AspNetCore.Mvc;
using TwoWheelerTaxi.Application.DTOs.Admin;
using TwoWheelerTaxi.Application.DTOs.Common;
using TwoWheelerTaxi.Application.DTOs.Rider;
using TwoWheelerTaxi.Application.Interfaces;

namespace TwoWheelerTaxi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    /// <summary>
    /// Get all riders pending approval
    /// </summary>
    [HttpGet("riders/pending")]
    [ProducesResponseType(typeof(ApiResponse<PendingRidersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingRiders()
    {
        var response = await _adminService.GetPendingRidersAsync();
        return Ok(ApiResponse<PendingRidersResponse>.SuccessResponse(response));
    }

    /// <summary>
    /// Approve a rider
    /// </summary>
    [HttpPatch("riders/{id:guid}/approve")]
    [ProducesResponseType(typeof(ApiResponse<RiderApprovalResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApproveRider(Guid id)
    {
        try
        {
            var response = await _adminService.ApproveRiderAsync(id);

            if (response == null)
            {
                return NotFound(ApiResponse<string>.FailureResponse("Rider not found"));
            }

            return Ok(ApiResponse<RiderApprovalResponse>.SuccessResponse(response, "Rider approved successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
        }
    }

    /// <summary>
    /// Reject a rider
    /// </summary>
    [HttpPatch("riders/{id:guid}/reject")]
    [ProducesResponseType(typeof(ApiResponse<RiderApprovalResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RejectRider(Guid id, [FromBody] RejectRiderRequest request)
    {
        try
        {
            var response = await _adminService.RejectRiderAsync(id, request.Reason);

            if (response == null)
            {
                return NotFound(ApiResponse<string>.FailureResponse("Rider not found"));
            }

            return Ok(ApiResponse<RiderApprovalResponse>.SuccessResponse(response, "Rider rejected"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
        }
    }
}
