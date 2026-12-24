using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Room_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<UserSessionDto>>> Login([FromBody] LoginRequestDto request)
        {
            var result = await authService.LoginAsync(request);
            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<UserSessionDto>>> Register([FromBody] RegisterRequestDto request)
        {
            var result = await authService.RegisterAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<ForgotPasswordRequestDto>>> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
        {
            ServiceResponse<ForgotPasswordRequestDto> result = await authService.ForgotPasswordAsync(request);
            return Ok(result);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<ResetPasswordRequestDto>>> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            ServiceResponse<ResetPasswordRequestDto> result = await authService.ResetPasswordAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> Logout()
        {
            var result = await authService.LogoutAsync();
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Sends a verification code.
        /// </summary>
        /// <param name="dto">The details required to send the verification code.</param>
        /// <returns>An action result indicating whether the verification code was sent. Returns 200 OK if successful; otherwise,
        /// returns 400 Bad Request.</returns>
        [HttpPost("send-code")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SendVerificationCode([FromBody] SendVerificationCodeDto dto)
        {
            bool sent = await authService.SendVerificationCodeAsync(dto);
            return sent ? Ok() : BadRequest("Unable to send verification code.");
        }

        /// <summary>
        /// Verifies an email registration code.
        /// </summary>
        /// <param name="dto">The verification code to validate.</param>
        /// <returns>An <see cref="OkResult"/> if the code is valid; otherwise, a <see cref="BadRequestObjectResult"/>.</returns>
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyCodeDto dto)
        {
            bool verified = await authService.VerifyRegistrationCodeAsync(dto);
            return verified ? Ok() : BadRequest("Invalid or expired verification code.");
        }

        /// <summary>
        /// Verifies a password reset code.
        /// </summary>
        /// <param name="dto">The verification code to validate.</param>
        /// <returns>An <see cref="OkResult"/> if the code is valid; otherwise, a <see cref="BadRequestObjectResult"/>.</returns>
        [HttpPost("verify-reset-code")]
        public async Task<IActionResult> VerifyResetCode([FromBody] VerifyCodeDto dto)
        {
            bool verified = await authService.VerifyResetPasswordCodeAsync(dto);
            return verified ? Ok() : BadRequest("Invalid or expired verification code.");
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<UserSessionDto>>> GetCurrentUser()
        {
            var result = await authService.GetCurrentUserAsync();
            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }
    }
}
