using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Events;
using BL_Room_Reservation.Shared.DTOs.EventSessions;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BL_Room_Reservation.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventService eventService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPublished([FromQuery] string? category, [FromQuery] string? search)
    {
        var result = await eventService.GetPublishedEventsAsync(category, search);
        return Ok(result);
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await eventService.GetEventBySlugAsync(slug);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("sessions/{sessionId:int}/seat-map")]
    public async Task<IActionResult> GetSessionSeatMap(int sessionId)
    {
        var result = await eventService.GetSessionSeatMapAsync(sessionId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("manage")]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> GetAllForManagement()
    {
        var result = await eventService.GetAllEventsForManagementAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventDTO dto)
    {
        var result = await eventService.CreateEventAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("sessions")]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> CreateSession([FromBody] CreateEventSessionDTO dto)
    {
        var result = await eventService.CreateSessionAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("sessions/{sessionId:int}/cancel")]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> CancelSession(int sessionId)
    {
        var result = await eventService.CancelSessionAsync(sessionId);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
