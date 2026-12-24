using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Rooms;
using BL_Room_Reservation.Shared.Interfaces;

namespace BL_Room_Reservation.Controllers;

[ApiController]
[Route("api/rooms")]
[Authorize]
public class RoomsController(IRoomService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ServiceResponse<List<RoomDto>>>> GetAll([FromQuery] string? searchTerm = null, [FromQuery] bool includeDeleted = false)
        => Ok(await service.GetAllAsync(searchTerm, includeDeleted));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceResponse<RoomDto>>> GetById(int id)
    {
        var result = await service.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse<RoomDto>>> Create([FromBody] RoomDto dto)
    {
        var result = await service.CreateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut]
    public async Task<ActionResult<ServiceResponse<RoomDto>>> Update([FromBody] RoomDto dto)
    {
        var result = await service.UpdateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ServiceResponse<bool>>> SoftDelete(int id)
    {
        var result = await service.SoftDeleteAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}/restore")]
    public async Task<ActionResult<ServiceResponse<bool>>> Restore(int id)
    {
        var result = await service.RestoreAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}