using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Events;
using BL_Room_Reservation.Shared.DTOs.EventSessions;
using BL_Room_Reservation.Shared.DTOs.Seats;
using BL_Room_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Room_Reservation.Client.Services
{
    public class ClientEventService(HttpClient http) : IEventService
    {
        public async Task<ServiceResponse<List<EventSummaryDTO>>> GetPublishedEventsAsync(string? category = null, string? search = null)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(category))
                queryParams.Add($"category={Uri.EscapeDataString(category)}");
            if (!string.IsNullOrWhiteSpace(search))
                queryParams.Add($"search={Uri.EscapeDataString(search)}");

            string url = "api/events" + (queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "");

            return await http.GetFromJsonAsync<ServiceResponse<List<EventSummaryDTO>>>(url)
                   ?? ServiceResponse<List<EventSummaryDTO>>.Fail("Failed to load events.");
        }

        public async Task<ServiceResponse<EventDetailDTO>> GetEventBySlugAsync(string slug)
        {
            var response = await http.GetAsync($"api/events/slug/{Uri.EscapeDataString(slug)}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<EventDetailDTO>>()
                   ?? ServiceResponse<EventDetailDTO>.Fail("Event not found.");
        }

        public async Task<ServiceResponse<SessionSeatMapDTO>> GetSessionSeatMapAsync(int sessionId)
        {
            var response = await http.GetAsync($"api/events/sessions/{sessionId}/seat-map");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<SessionSeatMapDTO>>()
                   ?? ServiceResponse<SessionSeatMapDTO>.Fail("Seat map not found.");
        }

        public async Task<ServiceResponse<List<EventSummaryDTO>>> GetAllEventsForManagementAsync()
        {
            return await http.GetFromJsonAsync<ServiceResponse<List<EventSummaryDTO>>>("api/events/manage")
                   ?? ServiceResponse<List<EventSummaryDTO>>.Fail("Failed to load events.");
        }

        public async Task<ServiceResponse<EventDetailDTO>> CreateEventAsync(CreateEventDTO dto)
        {
            var response = await http.PostAsJsonAsync("api/events", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<EventDetailDTO>>()
                   ?? ServiceResponse<EventDetailDTO>.Fail("Failed to create event.");
        }

        public async Task<ServiceResponse<EventSessionDto>> CreateSessionAsync(CreateEventSessionDTO dto)
        {
            var response = await http.PostAsJsonAsync("api/events/sessions", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<EventSessionDto>>()
                   ?? ServiceResponse<EventSessionDto>.Fail("Failed to create session.");
        }

        public async Task<ServiceResponse<bool>> CancelSessionAsync(int sessionId)
        {
            var response = await http.PatchAsync($"api/events/sessions/{sessionId}/cancel", null);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to cancel session.");
        }
    }
}
