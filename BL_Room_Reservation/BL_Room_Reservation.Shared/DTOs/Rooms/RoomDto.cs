using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Shared.DTOs.Rooms;

public class RoomDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RoomType Type { get; set; }
    public int Capacity { get; set; }
    public int RowsCount { get; set; }
    public int ColumnsCount { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
}