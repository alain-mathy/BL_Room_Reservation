using BL_Room_Reservation.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL_Room_Reservation.Shared.DTOs.Seats;

public class SeatDTO
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public int RowIndex { get; set; }
    public int ColumnIndex { get; set; }
    public SeatCategory Category { get; set; }
    public decimal Price { get; set; }
    public bool IsOccupied { get; set; }
    public bool IsActive { get; set; }
}