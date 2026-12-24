using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Events;

namespace BL_Room_Reservation.Shared.Interfaces;

public interface IEventService
{
    Task<ServiceResponse<List<EventDto>>> GetAllAsync(string? searchTerm = null, bool includeDeleted = false);
    Task<ServiceResponse<EventDto>> GetByIdAsync(int id);
    Task<ServiceResponse<EventDto>> CreateAsync(EventDto dto);
    Task<ServiceResponse<EventDto>> UpdateAsync(EventDto dto);
    Task<ServiceResponse<bool>> SoftDeleteAsync(int id);
    Task<ServiceResponse<bool>> RestoreAsync(int id);
}
