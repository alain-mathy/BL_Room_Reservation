using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResponse<List<UserManagementDto>>> GetAllUsersAsync(int? roleId = null, string? searchTerm = null, bool includeDeleted = false);
        Task<ServiceResponse<UserProfileDto>> GetUserProfileAsync(int? userId = null);
        Task<ServiceResponse<UserProfileDto>> UpdateUserProfileAsync(UpdateProfileRequestDto request, int? userId = null);
        Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordRequestDto request);
        Task<ServiceResponse<bool>> UpdateUserRoleAsync(UpdateUserRoleRequestDto request);
        Task<ServiceResponse<bool>> SoftDeleteUserAsync(DeleteAccountRequestDto request);
        Task<ServiceResponse<bool>> RestoreUserAsync(int userId);
        Task<bool> ResetPasswordAsync(ResetPasswordRequestDto dto);
    }
}
