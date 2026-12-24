using BL_Room_Reservation.Shared.DTOs.ReservationItems;
using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Shared.DTOs.Reservations;

public class ReservationDTO
{
    public int Id { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public int EventSessionId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateTime SessionStartTime { get; set; }
    public ReservationStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public List<ReservationItemDTO> Items { get; set; } = [];
    public string Currency { get; set; } = "EUR";

}