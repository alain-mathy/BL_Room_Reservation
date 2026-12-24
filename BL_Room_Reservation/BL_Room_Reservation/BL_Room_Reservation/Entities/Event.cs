using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    // SEO-friendly URL slug (e.g., "inception-imax-2026")
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Currency { get; set; } = "EUR";

    // Manager who created/manages this event
    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = default!;

    public ICollection<EventSession> Sessions { get; set; } = [];
}