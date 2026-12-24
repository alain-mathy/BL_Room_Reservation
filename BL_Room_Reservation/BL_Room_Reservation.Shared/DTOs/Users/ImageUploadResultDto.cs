using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Users
{
    public class ImageUploadResultDto
    {
        public bool IsSuccess { get; set; }
        public string? ImageUrl { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
