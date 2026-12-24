using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Reservations
{
    public class CreateReservationDTO
    {
        [Required]
        public int EventSessionId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Please select at least one seat.")]
        public List<int> SeatIds { get; set; } = [];
    }
}
