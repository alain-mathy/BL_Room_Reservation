using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.EventSessions;
using BL_Room_Reservation.Shared.Interfaces;

namespace BL_Room_Reservation.Controllers;

[ApiController]
[Route("api/eventsessions")]
[Authorize]
public class EventSessionsController(IEventService service) : ControllerBase
{
    //[HttpGet]
    //public async Task<ActionResult<ServiceResponse<List<EventSessionDto>>>> GetAll([FromQuery] string? searchTerm = null, [FromQuery] bool includeDeleted = false)
    //    => Ok(await service.GetAllAsync(searchTerm, includeDeleted));

    //[HttpGet("{id:int}")]
    //public async Task<ActionResult<ServiceResponse<EventSessionDto>>> GetById(int id)
    //{
    //    var result = await service.GetByIdAsync(id);
    //    return result.Success ? Ok(result) : NotFound(result);
    //}

    //[HttpPost]
    //public async Task<ActionResult<ServiceResponse<EventSessionDto>>> Create([FromBody] EventSessionDto dto)
    //{
    //    var result = await service.CreateAsync(dto);
    //    return result.Success ? Ok(result) : BadRequest(result);
    //}

    //[HttpPut]
    //public async Task<ActionResult<ServiceResponse<EventSessionDto>>> Update([FromBody] EventSessionDto dto)
    //{
    //    var result = await service.UpdateAsync(dto);
    //    return result.Success ? Ok(result) : BadRequest(result);
    //}

    //[HttpDelete("{id:int}")]
    //public async Task<ActionResult<ServiceResponse<bool>>> SoftDelete(int id)
    //{
    //    var result = await service.SoftDeleteAsync(id);
    //    return result.Success ? Ok(result) : BadRequest(result);
    //}

    //[HttpPut("{id:int}/restore")]
    //public async Task<ActionResult<ServiceResponse<bool>>> Restore(int id)
    //{
    //    var result = await service.RestoreAsync(id);
    //    return result.Success ? Ok(result) : BadRequest(result);
    //}
}