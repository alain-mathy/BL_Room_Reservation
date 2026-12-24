using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Entities;

public class Reservation
{
    public int Id { get; set; }

    // Unique booking reference (e.g., "RES-2026-84920")
    public string ReferenceCode { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public int EventSessionId { get; set; }
    public EventSession EventSession { get; set; } = default!;

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Used to release seats if the user abandons their dynamic cart
    public DateTime? ExpiresAt { get; set; }

    public ICollection<ReservationItem> Items { get; set; } = [];
}