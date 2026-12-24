using BL_Room_Reservation.Shared.DTOs.Admin;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IReservationService
    {
        Task<ServiceResponse<ReservationDTO>> CreatePendingReservationAsync(CreateReservationDTO dto);
        Task<ServiceResponse<ReservationDTO>> ConfirmReservationAsync(int reservationId);
        Task<ServiceResponse<bool>> CancelReservationAsync(int reservationId);
        Task<ServiceResponse<List<ReservationDTO>>> GetMyReservationsAsync();
        Task<ServiceResponse<List<ReservationDTO>>> GetSessionReservationsAsync(int sessionId);
        Task<ServiceResponse<DashboardStatsDTO>> GetDashboardStatsAsync();
    }
}
