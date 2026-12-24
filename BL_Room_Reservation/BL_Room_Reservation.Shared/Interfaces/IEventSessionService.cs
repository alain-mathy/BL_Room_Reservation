using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.EventSessions;

namespace BL_Room_Reservation.Shared.Interfaces;

public interface IEventSessionService
{
    Task<ServiceResponse<List<EventSessionDto>>> GetAllAsync(string? searchTerm = null, bool includeDeleted = false);
    Task<ServiceResponse<EventSessionDto>> GetByIdAsync(int id);
    Task<ServiceResponse<EventSessionDto>> CreateAsync(EventSessionDto dto);
    Task<ServiceResponse<EventSessionDto>> UpdateAsync(EventSessionDto dto);
    Task<ServiceResponse<bool>> SoftDeleteAsync(int id);
    Task<ServiceResponse<bool>> RestoreAsync(int id);
}
