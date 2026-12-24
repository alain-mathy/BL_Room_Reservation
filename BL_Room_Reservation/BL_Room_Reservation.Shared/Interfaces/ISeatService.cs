using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Seats;

namespace BL_Room_Reservation.Shared.Interfaces;

public interface ISeatService
{
    Task<ServiceResponse<List<SeatDto>>> GetAllAsync(string? searchTerm = null, bool includeDeleted = false);
    Task<ServiceResponse<SeatDto>> GetByIdAsync(int id);
    Task<ServiceResponse<SeatDto>> CreateAsync(SeatDto dto);
    Task<ServiceResponse<SeatDto>> UpdateAsync(SeatDto dto);
    Task<ServiceResponse<bool>> SoftDeleteAsync(int id);
    Task<ServiceResponse<bool>> RestoreAsync(int id);
}
