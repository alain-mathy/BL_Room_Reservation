using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BL_Room_Reservation.Client.Security
{
    public class PersistentClientAuthenticationStateProvider : AuthenticationStateProvider
    {
        private static readonly AuthenticationState UnauthenticatedState =
            new(new ClaimsPrincipal(new ClaimsIdentity()));

        private readonly Task<AuthenticationState> _authenticationStateTask;

        public PersistentClientAuthenticationStateProvider(
            PersistentComponentState state,
            IAuthService authService)
        {
            if (state.TryTakeFromJson<Dictionary<string, string?>>("AuthenticationStateInfo", out var userInfo)
                && userInfo is not null)
            {
                _authenticationStateTask = Task.FromResult(new AuthenticationState(BuildPrincipal(
                    userInfo.GetValueOrDefault("UserId"),
                    userInfo.GetValueOrDefault("Email"),
                    userInfo.GetValueOrDefault("FirstName"),
                    userInfo.GetValueOrDefault("LastName"),
                    userInfo.GetValueOrDefault("Role"))));
                return;
            }

            // Fetch session from /api/auth/me when prerender: false is used
            _authenticationStateTask = FetchFromApiAsync(authService);
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync() => _authenticationStateTask;

        private static async Task<AuthenticationState> FetchFromApiAsync(IAuthService authService)
        {
            try
            {
                var response = await authService.GetCurrentUserAsync();
                if (response.Success && response.Data is not null)
                {
                    var u = response.Data;
                    return new AuthenticationState(BuildPrincipal(
                        u.Id.ToString(), u.Email, u.FirstName, u.LastName, u.Role));
                }
            }
            catch
            {
                // Ignore errors and fallback to unauthenticated
            }

            return UnauthenticatedState;
        }

        private static ClaimsPrincipal BuildPrincipal(
            string? userId, string? email, string? firstName, string? lastName, string? role)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(email))
                return new ClaimsPrincipal(new ClaimsIdentity());

            var displayName = !string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName)
                ? $"{firstName} {lastName}"
                : email;

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, displayName),
            new(ClaimTypes.Email, email)
        };

            if (!string.IsNullOrEmpty(firstName)) claims.Add(new Claim(ClaimTypes.GivenName, firstName));
            if (!string.IsNullOrEmpty(lastName)) claims.Add(new Claim(ClaimTypes.Surname, lastName));
            if (!string.IsNullOrEmpty(role)) claims.Add(new Claim(ClaimTypes.Role, role));

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "CustomAuthType", ClaimTypes.Name, ClaimTypes.Role));
        }
    }
}
