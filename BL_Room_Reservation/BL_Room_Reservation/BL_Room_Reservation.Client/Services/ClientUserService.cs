using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Users;
using BL_Room_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Room_Reservation.Client.Services
{
    public class ClientUserService(HttpClient httpClient) : IUserService
    {
        public async Task<ServiceResponse<List<UserManagementDto>>> GetAllUsersAsync(int? roleId = null, string? searchTerm = null, bool includeDeleted = false)
        {
            var queryParams = new List<string>();
            if (roleId.HasValue && roleId.Value > 0)
                queryParams.Add($"roleId={roleId.Value}");
            if (!string.IsNullOrWhiteSpace(searchTerm))
                queryParams.Add($"search={Uri.EscapeDataString(searchTerm)}");
            if (includeDeleted)
                queryParams.Add("includeDeleted=true");

            var url = "api/users";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<UserManagementDto>>>(url);
            return result ?? ServiceResponse<List<UserManagementDto>>.Fail("Failed to load users.");
        }

        public async Task<ServiceResponse<UserProfileDto>> GetUserProfileAsync(int? userId = null)
            => await httpClient.GetFromJsonAsync<ServiceResponse<UserProfileDto>>($"api/users/profile/{userId}")
               ?? ServiceResponse<UserProfileDto>.Fail("Failed to load profile.");

        public async Task<ServiceResponse<UserProfileDto>> UpdateUserProfileAsync(UpdateProfileRequestDto request, int? userId = null)
        {
            var res = await httpClient.PutAsJsonAsync($"api/users/profile/{userId}", request);
            return await res.Content.ReadFromJsonAsync<ServiceResponse<UserProfileDto>>()
                   ?? ServiceResponse<UserProfileDto>.Fail("Failed to update profile.");
        }

        public async Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/users/change-password", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to change password.");
        }

        public async Task<ServiceResponse<bool>> UpdateUserRoleAsync(UpdateUserRoleRequestDto request)
        {
            var response = await httpClient.PutAsJsonAsync("api/users/role", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to update user role.");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteUserAsync(DeleteAccountRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/users/delete-account", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to delete user.");
        }

        public async Task<ServiceResponse<bool>> RestoreUserAsync(int userId)
        {
            var response = await httpClient.PutAsync($"api/users/{userId}/restore", null);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to restore user.");
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequestDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/users/reset-password", dto);
            return response.IsSuccessStatusCode;
        }

    }
}
