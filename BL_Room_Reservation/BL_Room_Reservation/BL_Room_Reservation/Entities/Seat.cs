using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Entities;

public class Seat
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = default!;

    // Human-readable label (e.g., "A1", "B12")
    public string Label { get; set; } = string.Empty;

    // Coordinates for the interactive SVG layout
    public int RowIndex { get; set; }
    public int ColumnIndex { get; set; }

    public SeatCategory Category { get; set; } = SeatCategory.Standard;

    // Price multiplier or surcharge (e.g., +5.00 for VIP)
    public decimal PriceSurcharge { get; set; } = 0m;
    public bool IsActive { get; set; } = true;

    public ICollection<ReservationItem> ReservationItems { get; set; } = [];
}