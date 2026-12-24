using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Admin
{
    public class SessionOccupancyDTO
    {
        public int SessionId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string RoomName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public int SoldSeats { get; set; }
        public int TotalSeats { get; set; }
        public decimal Revenue { get; set; }
        public double OccupancyRate => TotalSeats > 0 ? Math.Round((double)SoldSeats / TotalSeats * 100, 1) : 0;
        public string Currency { get; set; } = "EUR";

    }
}
