using BL_Room_Reservation.Data;
using BL_Room_Reservation.Security;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Users;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BL_Room_Reservation.Services
{
    public class ServerUserService(
            IAuthService authService,
            IPasswordHasher passwordHasher,
            IDbContextFactory<AppDbContext> dbFactory,
            IHttpContextAccessor httpContextAccessor) : IUserService
    {
        public async Task<ServiceResponse<List<UserManagementDto>>> GetAllUsersAsync(int? roleId = null, string? searchTerm = null, bool includeDeleted = false)
        {
            await using var dbContext = await dbFactory.CreateDbContextAsync();
            var query = dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .AsQueryable();

            if (roleId.HasValue && roleId.Value > 0)
            {
                query = query.Where(u => u.RoleId == roleId.Value);
            }


            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(u =>
                    u.FirstName.ToLower().Contains(term) ||
                    u.LastName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term) ||
                    (u.City != null && u.City.ToLower().Contains(term)));
            }

            var users = await query
                .OrderBy(u => u.IsDeleted)
                .ThenBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Select(u => new UserManagementDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    IsDeleted = u.IsDeleted
                })
                .ToListAsync();

            return ServiceResponse<List<UserManagementDto>>.Ok(users);
        }

        public async Task<ServiceResponse<UserProfileDto>> GetUserProfileAsync(int? userId = null)
        {
            var currentUserId = GetAuthenticatedUserId();
            if (currentUserId is null) return ServiceResponse<UserProfileDto>.Fail("Not authenticated.");

            // If an ID is provided and it's different from the current user, only an Admin/Manager can view it
            var targetId = userId ?? currentUserId.Value;
            if (targetId != currentUserId.Value && !IsCurrentUserAdmin())
                return ServiceResponse<UserProfileDto>.Fail("Access denied.");

            await using var dbContext = await dbFactory.CreateDbContextAsync();

            var user = await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == targetId);

            if (user is null) return ServiceResponse<UserProfileDto>.Fail("User not found.");

            return ServiceResponse<UserProfileDto>.Ok(new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ImageUrl = user.ImageUrl,
                DateOfBirth = user.DateOfBirth,
                Street = user.Street,
                HouseNumber = user.HouseNumber,
                PostalCode = user.PostalCode,
                City = user.City,
                RoleName = user.Role.Name,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            });
        }

        public async Task<ServiceResponse<UserProfileDto>> UpdateUserProfileAsync(UpdateProfileRequestDto request, int? userId = null)
        {
            var currentUserId = GetAuthenticatedUserId();
            if (currentUserId is null) return ServiceResponse<UserProfileDto>.Fail("Not authenticated.");

            var targetId = userId ?? currentUserId.Value;
            if (targetId != currentUserId.Value && !IsCurrentUserAdmin())
                return ServiceResponse<UserProfileDto>.Fail("Access denied.");

            await using var dbContext = await dbFactory.CreateDbContextAsync();

            var user = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == targetId);

            if (user is null) return ServiceResponse<UserProfileDto>.Fail("User not found.");

            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.DateOfBirth = request.DateOfBirth;
            user.ImageUrl = NormalizeOptionalString(request.ImageUrl);
            user.Street = NormalizeOptionalString(request.Street);
            user.HouseNumber = NormalizeOptionalString(request.HouseNumber);
            user.PostalCode = NormalizeOptionalString(request.PostalCode);
            user.City = NormalizeOptionalString(request.City);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            if (targetId == currentUserId.Value)
                await RefreshUserCookieAsync(user.Id, user.Email, user.FirstName, user.LastName, user.Role.Name);

            return await GetUserProfileAsync(targetId);
        }

        public async Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordRequestDto request)
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<bool>.Fail("User is not authenticated.");
            }

            await using var dbContext = await dbFactory.CreateDbContextAsync();
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId.Value && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("User not found.");
            }

            if (!passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            {
                return ServiceResponse<bool>.Fail("The current password is incorrect.");
            }

            user.PasswordHash = passwordHasher.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Password changed successfully.");
        }

        public async Task<ServiceResponse<bool>> UpdateUserRoleAsync(UpdateUserRoleRequestDto request)
        {
            var currentAdminId = GetAuthenticatedUserId();
            if (currentAdminId == request.UserId)
            {
                return ServiceResponse<bool>.Fail("You cannot change your own role.");
            }

            await using var dbContext = await dbFactory.CreateDbContextAsync();
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("Target user not found.");
            }

            var roleExists = await dbContext.Roles
                .AnyAsync(r => r.Id == (int)request.NewRole);

            if (!roleExists)
            {
                return ServiceResponse<bool>.Fail("Selected role does not exist.");
            }

            user.RoleId = (int)request.NewRole;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, $"User role updated to {request.NewRole}.");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteUserAsync(DeleteAccountRequestDto request)
        {
            var currentUserId = GetAuthenticatedUserId();
            if (currentUserId is null)
                return ServiceResponse<bool>.Fail("Not authenticated.");

            await using var dbContext = await dbFactory.CreateDbContextAsync();

            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == currentUserId.Value && !u.IsDeleted);

            if (user is null)
                return ServiceResponse<bool>.Fail("User not found.");

            // Empêcher la suppression du compte Admin principal (Id = 1)
            if (user.Id == 1 || user.RoleId == (int)UserRole.Admin)
                return ServiceResponse<bool>.Fail("Administrator accounts cannot be self-deleted.");

            // Vérifier le mot de passe saisi dans _deleteModel
            if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                return ServiceResponse<bool>.Fail("Incorrect password.");

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Your account has been deleted.");
        }

        public async Task<ServiceResponse<bool>> RestoreUserAsync(int userId)
        {
            await using var dbContext = await dbFactory.CreateDbContextAsync();
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("Deactivated user not found.");
            }

            user.IsDeleted = false;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            await authService.SendVerificationCodeAsync(new SendVerificationCodeDto { Email = user.Email, Purpose = "Register" });
            return ServiceResponse<bool>.Ok(true, "User account restored successfully.");
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequestDto dto)
        {
            await using var dbContext = await dbFactory.CreateDbContextAsync();
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user == null)
                return false;

            // Use your existing password hashing helper here
            user.PasswordHash = passwordHasher.HashPassword(dto.NewPassword);
            user.IsEmailConfirmed = true;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }

        private bool IsCurrentUserAdmin()
        {
            return httpContextAccessor.HttpContext?.User.IsInRole(nameof(UserRole.Admin)) == true;
        }


        private int? GetAuthenticatedUserId()
        {
            var claimValue = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out var id) ? id : null;
        }

        private static string? NormalizeOptionalString(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private async Task RefreshUserCookieAsync(int userId, string email, string firstName, string lastName, string roleName)
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null) return;

            var displayName = $"{firstName} {lastName}";
            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, displayName),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.GivenName, firstName),
            new(ClaimTypes.Surname, lastName),
            new(ClaimTypes.Role, roleName)
            ];

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                });
        }

    }
}
