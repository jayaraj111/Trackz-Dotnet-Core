using AdminDashboard.DtoModels;
using AdminDashboard.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AdminDashboard.Controllers;

[ApiController]
[Route("api/driver/trips")]
[Authorize]
public class DriverTripController : ControllerBase
{
    private readonly IDriverTripService _service;

    public DriverTripController(IDriverTripService service)
    {
        _service = service;
    }


    [HttpGet("today")]
    public async Task<IActionResult> GetTodayTrips()
    {
        int driverId = int.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException("UserId claim missing")
        );

        int companyId = int.Parse(User.FindFirst("companyId")!.Value);

        var trips = await _service.GetTodayTrips(driverId, companyId);

        return Ok(ApiResponse<object>.Ok(
            new { trips },
            "Today's trips fetched successfully"
        ));
    }



    [HttpPost("{tripId:int}/start")]
    public async Task<IActionResult> StartTrip(int tripId)
    {
        int driverId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value ?? throw new UnauthorizedAccessException("UserId claim missing"));
        int companyId = int.Parse(User.FindFirst("companyId")!.Value);

        var trip = await _service.StartTrip(tripId, driverId, companyId);

        if (trip == null)
        {
            return BadRequest(ApiResponse<object>.Fail(
                StatusCodes.Status400BadRequest,
                "Trip cannot be started",
                new List<string> { "Trip may already be started or completed" }
            ));
        }

        return Ok(ApiResponse<object>.Ok(
            new { trip }, 
            "Trip started successfully"
        ));
    }

    [HttpPost("{tripId:int}/end")]
    public async Task<IActionResult> EndTrip(int tripId)
    {
        int driverId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value ?? throw new UnauthorizedAccessException("UserId claim missing"));
        int companyId = int.Parse(User.FindFirst("companyId")!.Value);

        var trip = await _service.EndTrip(tripId, driverId, companyId);

        if (trip == null)
        {
            return BadRequest(ApiResponse<object>.Fail(
                StatusCodes.Status400BadRequest,
                "Trip cannot be ended",
                new List<string> { "Trip not started or already completed" }
            ));
        }

        return Ok(ApiResponse<object>.Ok(
            new { trip },  
            "Trip ended successfully"
        ));
    }

    [HttpPost("{tripId:int}/location")]
    public async Task<IActionResult> LogLocation(int tripId,[FromBody] TripLocationLogRequest request)
    {
        int driverId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("UserId claim missing"));
        int companyId = int.Parse(User.FindFirst("companyId")!.Value);

        var result = await _service.LogTripLocation(tripId, driverId, companyId, request);

        if (result == null)
        {
            return BadRequest(ApiResponse<object>.Fail(
                StatusCodes.Status400BadRequest,
                "Location logging failed",
                new List<string> { "Trip not started or invalid" }
            ));
        }

        return Ok(ApiResponse<object>.Ok(
            new { location = result },
            "Location logged successfully"
        ));
    }



}
