using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Events
{
    public class CreateEventDTO
    {
        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Range(15, 1440, ErrorMessage = "Duration must be between 15 and 1440 minutes.")]
        public int DurationMinutes { get; set; } = 120;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsPublished { get; set; } = true;
    }
}
