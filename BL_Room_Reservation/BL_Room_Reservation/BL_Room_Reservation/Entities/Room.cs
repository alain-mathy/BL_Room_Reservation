using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RoomType Type { get; set; }
    public int Capacity { get; set; }

    // SVG Grid dimensions for interactive seat map rendering
    public int RowsCount { get; set; }
    public int ColumnsCount { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Seat> Seats { get; set; } = [];
    public ICollection<EventSession> Sessions { get; set; } = [];
}