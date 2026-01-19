using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.Identity.Web;

using RctDataFeed10.Shared.Services;

namespace RctDataFeed10.Web.Services
{
    public sealed class WebPlatformAuthService : IPlatformAuthService
    {
        private readonly ITokenAcquisition _tokenAcquisition;
        private readonly NavigationManager _nav;
        private readonly IGetCurrentUserService _currentUser;
        private readonly IHttpContextAccessor _http;

        private static readonly string[] ApiScopes =
        {
            "api://c02ee8a1-c0f0-4bc0-8962-16844decc433/API.Access"
        };

        public WebPlatformAuthService(
            ITokenAcquisition tokenAcquisition,
            NavigationManager nav,
            IGetCurrentUserService currentUser,
            IHttpContextAccessor httpContextAccessor)
        {
            _tokenAcquisition = tokenAcquisition;
            _nav = nav;
            _currentUser = currentUser;
            _http = httpContextAccessor;
        }

        public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
        {
            // Optional early cancellation
            if (cancellationToken.IsCancellationRequested)
                return string.Empty;

            try
            {
                var user = _http.HttpContext?.User;
                if (user?.Identity?.IsAuthenticated != true)
                    return string.Empty;

                var authResult = await _tokenAcquisition.GetAuthenticationResultForUserAsync(ApiScopes, user: user);
                return authResult.AccessToken;
            }
            catch (MicrosoftIdentityWebChallengeUserException)
            {
                if (string.IsNullOrWhiteSpace(_currentUser.Current.DisplayName))
                {
                    _nav.NavigateTo("MicrosoftIdentity/Account/SignIn?returnUrl=/", forceLoad: true);
                }
                return string.Empty;
            }
        }

        public Task SignOutAndNavigateAsync()
        {
            _nav.NavigateTo("MicrosoftIdentity/Account/SignOut?redirectUri=/", true);
            return Task.CompletedTask;
        }

        public Task NavigateToSignInAsync()
        {
            // If already authenticated in HTTP context populate instead of redirect
            var ctxUser = _http.HttpContext?.User;
            if (ctxUser?.Identity?.IsAuthenticated == true)
            {
                PopulateFromClaims(ctxUser);
                return Task.CompletedTask;
            }

            if (!string.IsNullOrWhiteSpace(_currentUser.Current.DisplayName))
                return Task.CompletedTask;

            _nav.NavigateTo("MicrosoftIdentity/Account/SignIn?returnUrl=/", true);
            return Task.CompletedTask;
        }

        public void PopulateFromClaims(ClaimsPrincipal principal)
        {
            if (principal.Identity?.IsAuthenticated != true) return;
            if (!string.IsNullOrWhiteSpace(_currentUser.Current.DisplayName)) return;

            var displayName = principal.FindFirst("name")?.Value
                              ?? principal.FindFirst(ClaimTypes.Name)?.Value
                              ?? principal.Identity!.Name
                              ?? string.Empty;

            var email = principal.FindFirst(ClaimTypes.Email)?.Value
                        ?? principal.FindFirst("preferred_username")?.Value
                        ?? principal.FindFirst(ClaimTypes.Upn)?.Value
                        ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(displayName))
            {
                _currentUser.Set(new CurrentUser
                {
                    DisplayName = displayName,
                    Email = email
                });
            }
        }
    }
}