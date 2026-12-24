using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Reservations;
using BL_Room_Reservation.Shared.Interfaces;
using BL_Room_Reservation.Shared.Enums;

namespace BL_Room_Reservation.Controllers;

[ApiController]
[Route("api/reservations")]
[Authorize]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpPost("pending")]
    public async Task<IActionResult> CreatePending([FromBody] CreateReservationDTO dto)
    {
        var result = await reservationService.CreatePendingReservationAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:int}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var result = await reservationService.ConfirmReservationAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await reservationService.CancelReservationAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyReservations()
    {
        var result = await reservationService.GetMyReservationsAsync();
        return Ok(result);
    }

    [HttpGet("session/{sessionId:int}")]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> GetSessionReservations(int sessionId)
    {
        var result = await reservationService.GetSessionReservationsAsync(sessionId);
        return Ok(result);
    }

    [HttpGet("dashboard-stats")]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> GetDashboardStats()
    {
        var result = await reservationService.GetDashboardStatsAsync();
        return Ok(result);
    }

}