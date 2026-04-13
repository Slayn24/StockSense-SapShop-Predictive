using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace StockSense.Client
{
    public class PersistentAuthenticationStateProvider : AuthenticationStateProvider
    {
        private static readonly Task<AuthenticationState> _unauthenticatedTask =
            Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));

        private Task<AuthenticationState> _authStateTask = _unauthenticatedTask;

        public PersistentAuthenticationStateProvider(PersistentComponentState state)
        {
            // This safely pulls from your existing UserInfo class
            if (!state.TryTakeFromJson<UserInfo>(nameof(UserInfo), out var userInfo) || userInfo is null)
            {
                return;
            }

            // Because UserInfo uses 'required', we can directly map the claims without null checks!
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userInfo.UserId),
                new Claim(ClaimTypes.Name, userInfo.Email),
                new Claim(ClaimTypes.Email, userInfo.Email),
                new Claim(ClaimTypes.Role, userInfo.Role)
            };

            _authStateTask = Task.FromResult(
                new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims,
                    authenticationType: nameof(PersistentAuthenticationStateProvider)))));
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync() => _authStateTask;

        public void NotifyLogout()
        {
            // Overwrite the internal task so the Client physically forgets the user
            _authStateTask = _unauthenticatedTask;
            NotifyAuthenticationStateChanged(_authStateTask);
        }
    }
}