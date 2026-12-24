using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Events;
using BL_Room_Reservation.Shared.DTOs.EventSessions;
using BL_Room_Reservation.Shared.DTOs.Seats;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IEventService
    {
        // Public SSR catalog methods
        Task<ServiceResponse<List<EventSummaryDTO>>> GetPublishedEventsAsync(string? category = null, string? search = null);
        Task<ServiceResponse<EventDetailDTO>> GetEventBySlugAsync(string slug);
        Task<ServiceResponse<SessionSeatMapDTO>> GetSessionSeatMapAsync(int sessionId);

        // Manager & Admin management methods
        Task<ServiceResponse<List<EventSummaryDTO>>> GetAllEventsForManagementAsync();
        Task<ServiceResponse<EventDetailDTO>> CreateEventAsync(CreateEventDTO dto);
        Task<ServiceResponse<EventSessionDto>> CreateSessionAsync(CreateEventSessionDTO dto);
        Task<ServiceResponse<bool>> CancelSessionAsync(int sessionId);
    }
}
