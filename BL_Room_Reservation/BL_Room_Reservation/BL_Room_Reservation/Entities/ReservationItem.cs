using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Entities;

public class ReservationItem
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = default!;

    public int EventSessionId { get; set; }
    public EventSession EventSession { get; set; } = default!;

    public int SeatId { get; set; }
    public Seat Seat { get; set; } = default!;

    public decimal UnitPrice { get; set; }
}