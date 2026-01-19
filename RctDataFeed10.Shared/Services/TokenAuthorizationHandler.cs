using System.Diagnostics;
using System.Net.Http.Headers;

namespace RctDataFeed10.Shared.Services
{
    // Delegating handler lives in Shared; it must NOT reference MAUI-only classes.
    public sealed class TokenAuthorizationHandler : DelegatingHandler
    {
        private readonly IPlatformAuthService _platformAuth;
        private string? _cachedToken;
        private readonly SemaphoreSlim _tokenLock = new(1, 1);

        public TokenAuthorizationHandler(IPlatformAuthService platformAuth)
        {
            _platformAuth = platformAuth;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Only fetch a new token if we have none or caller explicitly opted out via a header.
            var needsToken = !request.Headers.Contains("X-Skip-Auth");
            if (needsToken)
            {
                var token = await GetOrFetchTokenAsync(cancellationToken).ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(token))
                {
                    Debug.WriteLine("[AUTH] No access token available. Request will proceed without Authorization header. " +
                                    $"Request: {request.Method} {request.RequestUri}");
                }
                else
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
            else
            {
                Debug.WriteLine("[AUTH] X-Skip-Auth present; skipping token attachment.");
            }

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        private async Task<string?> GetOrFetchTokenAsync(CancellationToken ct)
        {
            // Simple in-memory cache to avoid repeated silent calls per request burst.
            if (!string.IsNullOrWhiteSpace(_cachedToken))
                return _cachedToken;

            await _tokenLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                if (!string.IsNullOrWhiteSpace(_cachedToken))
                    return _cachedToken;

                var token = await _platformAuth.GetAccessTokenAsync(ct).ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(token))
                {
                    Debug.WriteLine("[AUTH] Platform auth returned empty token.");
                    return null;
                }

                _cachedToken = token;
                return token;
            }
            finally
            {
                _tokenLock.Release();
            }
        }
    }
}