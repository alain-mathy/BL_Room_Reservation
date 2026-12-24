using BL_Room_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Rooms
{
    public class CreateRoomDTO
    {
        [Required(ErrorMessage = "Room name is required.")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public RoomType Type { get; set; } = RoomType.CinemaHall;

        [Range(1, 50, ErrorMessage = "Rows must be between 1 and 50.")]
        public int RowsCount { get; set; } = 5;

        [Range(1, 50, ErrorMessage = "Columns must be between 1 and 50.")]
        public int ColumnsCount { get; set; } = 8;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }
}
