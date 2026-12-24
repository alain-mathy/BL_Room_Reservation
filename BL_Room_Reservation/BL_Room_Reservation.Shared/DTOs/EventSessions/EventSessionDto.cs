using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Shared.DTOs.EventSessions
{
    public class EventSessionDto
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BasePrice { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public bool IsCancelled { get; set; }
        public string Currency { get; set; } = "EUR";

    }
}