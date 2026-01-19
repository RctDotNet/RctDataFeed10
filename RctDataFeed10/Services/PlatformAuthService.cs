using System.Diagnostics;
using System.Security.Claims;

using Microsoft.Identity.Client;

using RctDataFeed10.MSALClient;
using RctDataFeed10.Shared.Services;

namespace RctDataFeed10.Services
{
    // MAUI implementation; safe to reference PublicClientSingleton & MsalConfig here.
    public sealed class PlatformAuthService : IPlatformAuthService
    {
        private static string? _cachedToken;
        private static DateTimeOffset _expiresOn;
        private static readonly object _lock = new();

        // Delegated API scope(s)
        private static readonly string[] ApiScopes = MsalConfig.ApiScopes;

        private readonly IGetCurrentUserService _currentUserService;

        public PlatformAuthService(IGetCurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
        {
            // Fast path (no lock) if we already have a valid token
            if (HasValidCachedToken())
                return Task.FromResult(_cachedToken!);

            return AcquireAndCacheAsync(cancellationToken);
        }

        private async Task<string> AcquireAndCacheAsync(CancellationToken ct)
        {
            // Prevent concurrent interactive prompts / acquisitions
            lock (_lock)
            {
                if (HasValidCachedToken())
                    return _cachedToken!;
            }

            string token;
            try
            {
                // Uses MSALClientHelper (silent first, interactive fallback)
                token = await PublicClientSingleton.Instance
                    .AcquireTokenSilentAsync(ApiScopes)
                    .ConfigureAwait(false);
            }
            catch (MsalUiRequiredException ex)
            {
                Debug.WriteLine($"[AUTH] UI required: {ex.Message}");
                // Explicit interactive fallback (should rarely reach here because helper already does it)
                var result = await PublicClientSingleton.Instance
                    .AcquireTokenInteractiveAsync(ApiScopes)
                    .ConfigureAwait(false);

                token = result.AccessToken;
                Cache(result);
            }
            catch (MsalException ex)
            {
                Debug.WriteLine($"[AUTH] MSAL error acquiring token: {ex.ErrorCode} {ex.Message}");
                return string.Empty;
            }

            // If helper already performed silent/interactive, capture AuthResult for expiry
            var authResult = PublicClientSingleton.Instance.MSALClientHelper.AuthResult;
            if (authResult is not null)
            {
                Cache(authResult);
            }
            else
            {
                // Fallback: we only have raw token (no expiry); force short lifetime
                lock (_lock)
                {
                    _cachedToken = token;
                    _expiresOn = DateTimeOffset.UtcNow.AddMinutes(5);
                }
            }

            return token;
        }

        private static bool HasValidCachedToken()
        {
            // Consider token valid if it expires later than 2 minutes from now (buffer)
            return !string.IsNullOrWhiteSpace(_cachedToken) &&
                   _expiresOn > DateTimeOffset.UtcNow.AddMinutes(2);
        }

        private static void Cache(AuthenticationResult result)
        {
            lock (_lock)
            {
                _cachedToken = result.AccessToken;
                _expiresOn = result.ExpiresOn;
            }
            Debug.WriteLine($"[AUTH] Cached API token expiring at {_expiresOn:u}");
        }

        public async Task SignOutAndNavigateAsync()
        {
            await PublicClientSingleton.Instance.SignOutAsync().ConfigureAwait(false);
            lock (_lock)
            {
                _cachedToken = null;
                _expiresOn = DateTimeOffset.MinValue;
            }
            _currentUserService.Set(new CurrentUser());
            await Shell.Current.GoToAsync("mainview");
        }

        public Task NavigateToSignInAsync()
        {
            // If you need to force interactive acquisition you can clear cache here.
            return Shell.Current.GoToAsync("mainview");
        }

        // MAUI: claims not provided; ignore.
        public void PopulateFromClaims(ClaimsPrincipal principal) { }
    }
}