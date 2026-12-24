using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.ReservationItems;

namespace BL_Room_Reservation.Shared.Interfaces;

public interface IReservationItemService
{
    Task<ServiceResponse<List<ReservationItemDto>>> GetAllAsync(string? searchTerm = null, bool includeDeleted = false);
    Task<ServiceResponse<ReservationItemDto>> GetByIdAsync(int id);
    Task<ServiceResponse<ReservationItemDto>> CreateAsync(ReservationItemDto dto);
    Task<ServiceResponse<ReservationItemDto>> UpdateAsync(ReservationItemDto dto);
    Task<ServiceResponse<bool>> SoftDeleteAsync(int id);
    Task<ServiceResponse<bool>> RestoreAsync(int id);
}
