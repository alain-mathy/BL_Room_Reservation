using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Reservations;

namespace BL_Room_Reservation.Shared.Interfaces;

public interface IReservationService
{
    Task<ServiceResponse<List<ReservationDto>>> GetAllAsync(string? searchTerm = null, bool includeDeleted = false);
    Task<ServiceResponse<ReservationDto>> GetByIdAsync(int id);
    Task<ServiceResponse<ReservationDto>> CreateAsync(ReservationDto dto);
    Task<ServiceResponse<ReservationDto>> UpdateAsync(ReservationDto dto);
    Task<ServiceResponse<bool>> SoftDeleteAsync(int id);
    Task<ServiceResponse<bool>> RestoreAsync(int id);
}
