using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Room_Reservation.Client.Services
{
    public class ClientAuthService(HttpClient httpClient) : IAuthService
    {
        public async Task<ServiceResponse<UserSessionDto>> LoginAsync(LoginRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserSessionDto>>();

            return result ?? ServiceResponse<UserSessionDto>.Fail("Unexpected error during login.");
        }

        public async Task<ServiceResponse<UserSessionDto>> RegisterAsync(RegisterRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/register", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserSessionDto>>();

            return result ?? ServiceResponse<UserSessionDto>.Fail("Unexpected error during registration.");
        }

        public async Task<ServiceResponse<ForgotPasswordRequestDto>> ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/auth/forgot-password", request);
            ServiceResponse<ForgotPasswordRequestDto>? result = await response.Content.ReadFromJsonAsync<ServiceResponse<ForgotPasswordRequestDto>>();
            return result ?? ServiceResponse<ForgotPasswordRequestDto>.Fail("Unexpected server response.");
        }

        public async Task<ServiceResponse<ResetPasswordRequestDto>> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/auth/reset-password", request);
            ServiceResponse<ResetPasswordRequestDto>? result = await response.Content.ReadFromJsonAsync<ServiceResponse<ResetPasswordRequestDto>>();
            return result ?? ServiceResponse<ResetPasswordRequestDto>.Fail("Unexpected server response.");
        }

        public async Task<ServiceResponse<bool>> LogoutAsync()
        {
            var response = await httpClient.PostAsync("api/auth/logout", null);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();

            return result ?? ServiceResponse<bool>.Fail("Unexpected error during logout.");
        }

        public async Task<bool> SendVerificationCodeAsync(SendVerificationCodeDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/send-code", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> VerifyRegistrationCodeAsync(VerifyCodeDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/verify-email", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> VerifyResetPasswordCodeAsync(VerifyCodeDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/verify-reset-code", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<ServiceResponse<UserSessionDto>> GetCurrentUserAsync()
        {
            var response = await httpClient.GetAsync("api/auth/me");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return ServiceResponse<UserSessionDto>.Fail("Not authenticated.");
            }

            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserSessionDto>>();
            return result ?? ServiceResponse<UserSessionDto>.Fail("Unable to retrieve current user session.");
        }
    }
}

