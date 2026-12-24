using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Rooms;

namespace BL_Room_Reservation.Shared.Interfaces;

public interface IRoomService
{
    Task<ServiceResponse<List<RoomDto>>> GetAllAsync(string? searchTerm = null, bool includeDeleted = false);
    Task<ServiceResponse<RoomDto>> GetByIdAsync(int id);
    Task<ServiceResponse<RoomDto>> CreateAsync(RoomDto dto);
    Task<ServiceResponse<RoomDto>> UpdateAsync(RoomDto dto);
    Task<ServiceResponse<bool>> SoftDeleteAsync(int id);
    Task<ServiceResponse<bool>> RestoreAsync(int id);
}
