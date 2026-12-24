using BL_Room_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Users
{
    public class UpdateUserRoleRequestDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public UserRole NewRole { get; set; }
    }
}
