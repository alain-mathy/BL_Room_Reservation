using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Rooms;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IRoomService
    {
        Task<ServiceResponse<List<RoomDTO>>> GetAllRoomsAsync();
        Task<ServiceResponse<RoomDTO>> GetRoomByIdAsync(int id);
        Task<ServiceResponse<RoomDTO>> CreateRoomAsync(CreateRoomDTO dto);
        Task<ServiceResponse<bool>> ToggleRoomStatusAsync(int id);
    }
}
