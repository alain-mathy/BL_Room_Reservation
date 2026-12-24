using BL_Room_Reservation.Shared.DTOs.Role;
using BL_Room_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Room_Reservation.Client.Services
{
    public class ClientRoleService(HttpClient http) : IRoleService
    {
        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            return await http.GetFromJsonAsync<List<RoleDto>>("api/roles") ?? [];
        }

        public async Task<RoleDto?> GetRoleByIdAsync(int id)
        {
            var response = await http.GetAsync($"api/roles/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<RoleDto>();
        }
    }
}
