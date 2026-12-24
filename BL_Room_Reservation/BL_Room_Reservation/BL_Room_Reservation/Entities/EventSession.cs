using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Entities;

public class EventSession
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event Event { get; set; } = default!;

    public int RoomId { get; set; }
    public Room Room { get; set; } = default!;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsCancelled { get; set; } = false;
    public string Currency { get; set; } = "EUR";

    public ICollection<Reservation> Reservations { get; set; } = [];
    public ICollection<ReservationItem> ReservationItems { get; set; } = [];
}