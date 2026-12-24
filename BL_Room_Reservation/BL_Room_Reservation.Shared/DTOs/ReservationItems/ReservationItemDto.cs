using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Shared.DTOs.ReservationItems;

public class ReservationItemDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; }
}