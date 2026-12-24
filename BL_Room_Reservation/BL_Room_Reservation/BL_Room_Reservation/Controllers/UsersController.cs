using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Users;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Room_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<List<UserManagementDto>>>> GetAllUsers()
        {
            var result = await userService.GetAllUsersAsync();
            return Ok(result);
        }

        [HttpGet("profile/{id:int?}")]
        public async Task<ActionResult<ServiceResponse<UserProfileDto>>> GetProfile(int? id = null)
        {
            var result = await userService.GetUserProfileAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPut("profile/{id:int?}")]
        public async Task<ActionResult<ServiceResponse<UserProfileDto>>> UpdateProfile([FromBody] UpdateProfileRequestDto request, int? id = null)
        {
            var result = await userService.UpdateUserProfileAsync(request, id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<ServiceResponse<bool>>> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            var result = await userService.ChangePasswordAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("role")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<ServiceResponse<bool>>> UpdateUserRole([FromBody] UpdateUserRoleRequestDto request)
        {
            var result = await userService.UpdateUserRoleAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("delete-account")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> SoftDeleteUser([FromBody] DeleteAccountRequestDto request)
        {
            var result = await userService.SoftDeleteUserAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(result);
        }

        [HttpPut("{id:int}/restore")]
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        public async Task<ActionResult<ServiceResponse<bool>>> RestoreUser(int id)
        {
            var result = await userService.RestoreUserAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto)
        {
            bool reset = await userService.ResetPasswordAsync(dto);
            return reset ? Ok() : BadRequest("Unable to reset password.");
        }

        [HttpPost("upload-avatar")]
        public async Task<ActionResult<ImageUploadResultDto>> UploadAvatar(
                IFormFile? file,
                [FromServices] IWebHostEnvironment environment)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest(new ImageUploadResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = "No file was selected."
                });
            }

            const long maxFileSize = 2 * 1024 * 1024; // 2 MB
            if (file.Length > maxFileSize)
            {
                return BadRequest(new ImageUploadResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = "File size must not exceed 2 MB."
                });
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string[] allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new ImageUploadResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = "Only JPG, PNG, and WEBP images are allowed."
                });
            }

            string webRootPath = environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsFolder = Path.Combine(webRootPath, "uploads", "avatars");
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using (FileStream stream = new(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string relativeUrl = $"/uploads/avatars/{uniqueFileName}";

            return Ok(new ImageUploadResultDto
            {
                IsSuccess = true,
                ImageUrl = relativeUrl
            });
        }
    }
}
