using BL_Room_Reservation.Data;
using BL_Room_Reservation.Entities;
using BL_Room_Reservation.Security;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BL_Room_Reservation.Services
{
    public class ServerAuthService(
            AppDbContext context,
            IPasswordHasher passwordHasher,
            IHttpContextAccessor httpContextAccessor,
            IEmailService emailService
        ) : IAuthService
    {
        public async Task<ServiceResponse<UserSessionDto>> LoginAsync(LoginRequestDto request)
        {

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);



            if (user is null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return ServiceResponse<UserSessionDto>.Fail("Invalid email or password.");
            }

            if (user.IsDeleted)
            {
                return ServiceResponse<UserSessionDto>.Fail($"ACCOUNT_DELETED:{user.Id}");
            }

            user.LastLogin = DateTime.UtcNow;
            await context.SaveChangesAsync();

            var sessionDto = new UserSessionDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.Name,
                RememberMe = request.RememberMe
            };

            await SignInUserAsync(sessionDto);

            return ServiceResponse<UserSessionDto>.Ok(sessionDto, "Login successful.");
        }

        public async Task<ServiceResponse<UserSessionDto>> RegisterAsync(RegisterRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            // Check if an active or soft-deleted account already uses this email (due to unique index)
            var emailExists = await context.Users
                .AnyAsync(u => u.Email.ToLower() == normalizedEmail);

            if (emailExists)
            {
                return ServiceResponse<UserSessionDto>.Fail("An account with this email already exists.");
            }

            var defaultRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Id == (int)UserRole.User);

            if (defaultRole is null)
            {
                return ServiceResponse<UserSessionDto>.Fail("Default user role is not configured in the database.");
            }

            var newUser = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = normalizedEmail,
                PasswordHash = passwordHasher.HashPassword(request.Password),
                DateOfBirth = request.DateOfBirth,
                ImageUrl = NormalizeOptionalString(request.ImageUrl),
                Street = NormalizeOptionalString(request.Street),
                HouseNumber = NormalizeOptionalString(request.HouseNumber),
                PostalCode = NormalizeOptionalString(request.PostalCode),
                City = NormalizeOptionalString(request.City),
                RoleId = defaultRole.Id,
                CreatedAt = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow,
                IsDeleted = false
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();

            var sessionDto = new UserSessionDto
            {
                Id = newUser.Id,
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Role = defaultRole.Name
            };

            await SendVerificationCodeAsync(new SendVerificationCodeDto { Email = newUser.Email, Purpose = "Register" });

            return ServiceResponse<UserSessionDto>.Ok(sessionDto, "Registration successful.");
        }

        public async Task<ServiceResponse<ForgotPasswordRequestDto>> ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            string normalizedEmail = request.Email.Trim().ToLowerInvariant();
            User? user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            user.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return ServiceResponse<ForgotPasswordRequestDto>.Ok(null, "Password reset successfully.");
        }

        public async Task<ServiceResponse<ResetPasswordRequestDto>> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            string normalizedEmail = request.Email.Trim().ToLowerInvariant();

            User? user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user is null || user.Role.Name == nameof(UserRole.Admin))
            {
                return ServiceResponse<ResetPasswordRequestDto>.Fail("Invalid password reset request.");
            }

            user.PasswordHash = passwordHasher.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return ServiceResponse<ResetPasswordRequestDto>.Ok(null, "Password reset successfully.");
        }

        public async Task<ServiceResponse<bool>> LogoutAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return ServiceResponse<bool>.Fail("HTTP context is unavailable.");
            }

            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return ServiceResponse<bool>.Ok(true, "Logged out successfully.");
        }

        public async Task<ServiceResponse<UserSessionDto>> GetCurrentUserAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;
            var principal = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(principal, out int userId))
            {
                return ServiceResponse<UserSessionDto>.Fail("User is not authenticated.");
            }

            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

            if (user is null)
            {
                await LogoutAsync();
                return ServiceResponse<UserSessionDto>.Fail("User account is no longer active.");
            }

            var sessionDto = new UserSessionDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.Name
            };

            return ServiceResponse<UserSessionDto>.Ok(sessionDto);
        }

        public async Task<bool> SendVerificationCodeAsync(SendVerificationCodeDto dto)
        {
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user == null)
                return false;

            string code = GenerateSixDigitCode();
            user.VerificationCode = code;
            user.VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
            await context.SaveChangesAsync();

            bool isReset = dto.Purpose.Equals("ResetPassword", StringComparison.OrdinalIgnoreCase);
            string subject = isReset
                ? "BL_Room_Reservation - Password Reset Verification Code"
                : "BL_Room_Reservation - Verify Your Email Address";

            string title = isReset ? "Reset Your Password" : "Confirm Your Email Address";
            string description = isReset
                ? "Use the 6-digit security code below to verify your identity and reset your password."
                : "Welcome to BL_Room_Reservation! Enter the 6-digit verification code below to activate your account.";

            string htmlBody = $@"
        <div style='font-family: Arial, sans-serif; color: #333; max-width: 520px; margin: auto;'>
            <h2 style='color: #0d6efd;'>{title}</h2>
            <p>Hello {user.FirstName},</p>
            <p>{description}</p>
            <div style='background-color: #f8f9fa; border: 1px solid #dee2e6; border-radius: 8px; padding: 20px; text-align: center; margin: 24px 0;'>
                <span style='font-size: 32px; font-weight: bold; letter-spacing: 8px; color: #0d6efd;'>{code}</span>
            </div>
            <p style='font-size: 13px; color: #6c757d;'>This code will expire in <strong>15 minutes</strong>. If you did not request this, please ignore this email.</p>
        </div>";

            await emailService.SendEmailWithAttachmentAsync(
                user.Email,
                $"{user.FirstName} {user.LastName}",
                subject,
                htmlBody);

            return true;
        }

        public async Task<bool> VerifyRegistrationCodeAsync(VerifyCodeDto dto)
        {
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user == null
                || user.VerificationCode != dto.Code
                || !user.VerificationCodeExpiresAt.HasValue
                || user.VerificationCodeExpiresAt.Value < DateTime.UtcNow)
            {
                return false;
            }

            user.IsEmailConfirmed = true;
            user.VerificationCode = null;
            user.VerificationCodeExpiresAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerifyResetPasswordCodeAsync(VerifyCodeDto dto)
        {
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user == null
                || user.VerificationCode != dto.Code
                || !user.VerificationCodeExpiresAt.HasValue
                || user.VerificationCodeExpiresAt.Value < DateTime.UtcNow)
            {
                return false;
            }

            // Clear the used code so it cannot be replayed
            user.VerificationCode = null;
            user.VerificationCodeExpiresAt = null;
            await context.SaveChangesAsync();

            return true;
        }

        private static string GenerateSixDigitCode()
        {
            return Random.Shared.Next(100000, 999999).ToString();
        }

        private async Task SignInUserAsync(UserSessionDto user)
        {
            HttpContext? httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null) return;
            string displayName = $"{user.FirstName} {user.LastName}";
            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, displayName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.GivenName, user.FirstName),
                new(ClaimTypes.Surname, user.LastName),
                new(ClaimTypes.Role, user.Role)
            ];
            ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);

            await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            });
        }

        private static string? NormalizeOptionalString(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
