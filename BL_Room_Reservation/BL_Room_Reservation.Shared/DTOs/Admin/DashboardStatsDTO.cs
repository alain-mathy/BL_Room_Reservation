using BL_Room_Reservation.Shared.DTOs.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Admin
{
    public class DashboardStatsDTO
    {
        public decimal TotalRevenue { get; set; }
        public int ConfirmedBookingsCount { get; set; }
        public int TotalTicketsSold { get; set; }
        public double AverageOccupancyRate { get; set; }
        public List<SessionOccupancyDTO> UpcomingSessions { get; set; } = [];
        public List<ReservationDTO> RecentBookings { get; set; } = [];
        public string Currency { get; set; } = "EUR";

    }
}
