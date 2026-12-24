using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Reservations;
using BL_Room_Reservation.Shared.Interfaces;

namespace BL_Room_Reservation.Controllers;

[ApiController]
[Route("api/reservations")]
[Authorize]
public class ReservationsController(IReservationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ServiceResponse<List<ReservationDto>>>> GetAll([FromQuery] string? searchTerm = null, [FromQuery] bool includeDeleted = false)
        => Ok(await service.GetAllAsync(searchTerm, includeDeleted));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceResponse<ReservationDto>>> GetById(int id)
    {
        var result = await service.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse<ReservationDto>>> Create([FromBody] ReservationDto dto)
    {
        var result = await service.CreateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut]
    public async Task<ActionResult<ServiceResponse<ReservationDto>>> Update([FromBody] ReservationDto dto)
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