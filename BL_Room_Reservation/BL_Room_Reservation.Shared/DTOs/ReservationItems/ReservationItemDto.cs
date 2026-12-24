using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Shared.DTOs.ReservationItems;

public class ReservationItemDTO
{
    public int SeatId { get; set; }
    public string SeatLabel { get; set; } = string.Empty;
    public SeatCategory Category { get; set; }
    public decimal UnitPrice { get; set; }
}