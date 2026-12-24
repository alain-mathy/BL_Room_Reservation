using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Rooms;
using BL_Room_Reservation.Shared.Interfaces;
using BL_Room_Reservation.Shared.Enums;

namespace BL_Room_Reservation.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await roomService.GetAllRoomsAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await roomService.GetRoomByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> Create([FromBody] CreateRoomDTO dto)
    {
        var result = await roomService.CreateRoomAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/toggle-status")]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var result = await roomService.ToggleRoomStatusAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}