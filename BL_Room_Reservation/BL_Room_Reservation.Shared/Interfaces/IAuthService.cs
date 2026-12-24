
using BL_Room_Reservation.Shared.DTOs.Auth;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResponse<UserSessionDto>> LoginAsync(LoginRequestDto request);
        Task<ServiceResponse<UserSessionDto>> RegisterAsync(RegisterRequestDto request);
        Task<ServiceResponse<bool>> LogoutAsync();
        Task<ServiceResponse<UserSessionDto>> GetCurrentUserAsync();
        Task<ServiceResponse<ForgotPasswordRequestDto>> ForgotPasswordAsync(ForgotPasswordRequestDto request);
        Task<ServiceResponse<ResetPasswordRequestDto>> ResetPasswordAsync(ResetPasswordRequestDto request);
        /// <summary>
        /// Sends a verification code using the specified details.  
        /// </summary>
        /// <param name="dto">The details required to send the verification code.</param>
        /// <returns>A task representing the asynchronous operation. The result is true if the verification code was sent
        /// successfully; otherwise, false.</returns>
        Task<bool> SendVerificationCodeAsync(SendVerificationCodeDto dto);

        /// <summary>
        /// Verifies a registration code asynchronously.
        /// </summary>
        /// <param name="dto">The registration code verification details.</param>
        /// <returns>A task whose result is <c>true</c> if the registration code is valid; otherwise, <c>false</c>.</returns>
        Task<bool> VerifyRegistrationCodeAsync(VerifyCodeDto dto);

        /// <summary>
        /// Verifies whether the password reset code is valid.
        /// </summary>
        /// <param name="dto">The verification code details.</param>
        /// <returns><see langword="true"/> when the password reset code is valid; otherwise, <see langword="false"/>.</returns>
        Task<bool> VerifyResetPasswordCodeAsync(VerifyCodeDto dto);
    }
}
