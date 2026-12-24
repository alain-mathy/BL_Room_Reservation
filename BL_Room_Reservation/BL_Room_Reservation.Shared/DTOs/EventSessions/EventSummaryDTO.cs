using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.EventSessions
{
    public class EventSummaryDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsPublished { get; set; }
        public decimal? StartingPrice { get; set; }
        public DateTime? NextSessionDate { get; set; }
        public int UpcomingSessionsCount { get; set; }
        public string Currency { get; set; } = "EUR";

    }
}
