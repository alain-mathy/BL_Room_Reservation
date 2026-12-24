using BL_Room_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Seats
{
    public class SessionSeatMapDTO
    {
        public int SessionId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string EventSlug { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BasePrice { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public RoomType RoomType { get; set; }
        public int RowsCount { get; set; }
        public int ColumnsCount { get; set; }
        public List<SeatDTO> Seats { get; set; } = [];
        public string Currency { get; set; } = "EUR";

    }
}
