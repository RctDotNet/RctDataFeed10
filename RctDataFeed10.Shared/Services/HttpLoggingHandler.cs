using System.Diagnostics;

namespace RctDataFeed10.Shared.Services;

public sealed class HttpLoggingHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var authScheme = request.Headers.Authorization?.Scheme;
        var tokenPrefix = request.Headers.Authorization?.Parameter is string t && t.Length > 16
            ? t[..16] : null;

        Debug.WriteLine($"[HTTP] {request.Method} {request.RequestUri} Auth:{authScheme} TokenPrefix:{tokenPrefix}");

        var response = await base.SendAsync(request, cancellationToken);

        Debug.WriteLine($"[HTTP] {(int)response.StatusCode} {response.ReasonPhrase}");

        return response;
    }
}