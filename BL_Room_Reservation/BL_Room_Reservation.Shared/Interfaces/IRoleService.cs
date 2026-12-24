using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Role;
using BL_Room_Reservation.Shared.DTOs.Rooms;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByIdAsync(int id);
    }
}
