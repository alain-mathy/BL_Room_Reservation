using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Auth
{
    public class UserSessionDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool RememberMe { get; set; } = false;
        public string Role { get; set; } = string.Empty;
    }
}
