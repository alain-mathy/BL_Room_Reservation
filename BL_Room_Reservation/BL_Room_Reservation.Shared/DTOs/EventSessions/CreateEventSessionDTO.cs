using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.EventSessions
{
    public class CreateEventSessionDTO
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        public DateTime StartTime { get; set; } = DateTime.Now.AddDays(1);

        [Range(0, 10000, ErrorMessage = "Base price cannot be negative.")]
        public decimal BasePrice { get; set; } = 12.00m;
        public string Currency { get; set; } = "EUR";

    }
}
