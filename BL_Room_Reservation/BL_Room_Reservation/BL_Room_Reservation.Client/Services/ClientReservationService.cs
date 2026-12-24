using BL_Room_Reservation.Shared.DTOs.Admin;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Reservations;
using BL_Room_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Room_Reservation.Client.Services
{
    public class ClientReservationService(HttpClient http) : IReservationService
    {
        public async Task<ServiceResponse<ReservationDTO>> CreatePendingReservationAsync(CreateReservationDTO dto)
        {
            var response = await http.PostAsJsonAsync("api/reservations/pending", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<ReservationDTO>>()
                   ?? ServiceResponse<ReservationDTO>.Fail("Failed to lock selected seats.");
        }

        public async Task<ServiceResponse<ReservationDTO>> ConfirmReservationAsync(int reservationId)
        {
            var response = await http.PostAsync($"api/reservations/{reservationId}/confirm", null);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<ReservationDTO>>()
                   ?? ServiceResponse<ReservationDTO>.Fail("Failed to confirm reservation.");
        }

        public async Task<ServiceResponse<bool>> CancelReservationAsync(int reservationId)
        {
            var response = await http.DeleteAsync($"api/reservations/{reservationId}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to cancel reservation.");
        }

        public async Task<ServiceResponse<List<ReservationDTO>>> GetMyReservationsAsync()
        {
            return await http.GetFromJsonAsync<ServiceResponse<List<ReservationDTO>>>("api/reservations/my")
                   ?? ServiceResponse<List<ReservationDTO>>.Fail("Failed to load reservations.");
        }

        public async Task<ServiceResponse<List<ReservationDTO>>> GetSessionReservationsAsync(int sessionId)
        {
            return await http.GetFromJsonAsync<ServiceResponse<List<ReservationDTO>>>($"api/reservations/session/{sessionId}")
                   ?? ServiceResponse<List<ReservationDTO>>.Fail("Failed to load session reservations.");
        }

        public async Task<ServiceResponse<DashboardStatsDTO>> GetDashboardStatsAsync()
        {
            return await http.GetFromJsonAsync<ServiceResponse<DashboardStatsDTO>>("api/reservations/dashboard-stats")
                   ?? ServiceResponse<DashboardStatsDTO>.Fail("Failed to load dashboard statistics.");
        }

    }
}
