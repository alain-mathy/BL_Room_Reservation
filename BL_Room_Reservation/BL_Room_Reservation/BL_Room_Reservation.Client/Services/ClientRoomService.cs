using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Rooms;
using BL_Room_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Room_Reservation.Client.Services
{
    public class ClientRoomService(HttpClient http) : IRoomService
    {
        public async Task<ServiceResponse<List<RoomDTO>>> GetAllRoomsAsync()
        {
            return await http.GetFromJsonAsync<ServiceResponse<List<RoomDTO>>>("api/rooms")
                   ?? ServiceResponse<List<RoomDTO>>.Fail("Failed to load rooms.");
        }

        public async Task<ServiceResponse<RoomDTO>> GetRoomByIdAsync(int id)
        {
            var response = await http.GetAsync($"api/rooms/{id}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<RoomDTO>>()
                   ?? ServiceResponse<RoomDTO>.Fail("Room not found.");
        }

        public async Task<ServiceResponse<RoomDTO>> CreateRoomAsync(CreateRoomDTO dto)
        {
            var response = await http.PostAsJsonAsync("api/rooms", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<RoomDTO>>()
                   ?? ServiceResponse<RoomDTO>.Fail("Failed to create room.");
        }

        public async Task<ServiceResponse<bool>> ToggleRoomStatusAsync(int id)
        {
            var response = await http.PatchAsync($"api/rooms/{id}/toggle-status", null);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to update room status.");
        }
    }
}
