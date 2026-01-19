using Microsoft.Identity.Client;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

public static class IdentityService
{
    private static IPublicClientApplication _pca;

    private static readonly string _clientId = "2fd808ff-d808-43a3-be34-93302e7756c3";
    private static readonly string _tenantId = "c5ebcff3-b826-40a7-90e0-33e7969207ee";
    private static readonly string[] _apiScopes = ["api://c02ee8a1-c0f0-4bc0-8962-16844decc433/API.Access"];

    private static string _redirectUri = "http://localhost";

    // Generic parent resolver to avoid platform types in Shared
    private static Func<object>? _parentWindowResolver;

    public static bool IsAuthenticated { get; private set; }
    public static string? AccessToken { get; private set; }
    public static string? DisplayName { get; private set; }
    public static event Action? OnAuthenticated;

    static IdentityService() => Configure(_redirectUri);

    public static void Configure(string? redirectUri = null)
    {
        _redirectUri = string.IsNullOrWhiteSpace(redirectUri) ? "http://localhost" : redirectUri;

        _pca = PublicClientApplicationBuilder
            .Create(_clientId)
            .WithAuthority(AzureCloudInstance.AzurePublic, _tenantId)
            .WithRedirectUri(_redirectUri)
            .Build();
    }

    public static void SetParentWindowResolver(Func<object> parentResolver)
        => _parentWindowResolver = parentResolver;

    public static async Task<string> AcquireApiTokenAsync()
    {
        var accounts = await _pca.GetAccountsAsync();
        AuthenticationResult result;

        try
        {
            result = await _pca
                .AcquireTokenSilent(_apiScopes, accounts.FirstOrDefault())
                .ExecuteAsync();
        }
        catch (MsalUiRequiredException)
        {
            var interactive = _pca
                .AcquireTokenInteractive(_apiScopes)
                .WithUseEmbeddedWebView(false);

            if (_parentWindowResolver is not null)
            {
                var parentWindow = _parentWindowResolver.Invoke();
                interactive = interactive.WithParentActivityOrWindow(parentWindow);
            }

            result = await interactive.ExecuteAsync();
        }

        AccessToken = result.AccessToken;
        IsAuthenticated = true;
        ExtractClaims(result.AccessToken);
        OnAuthenticated?.Invoke();
        return result.AccessToken;
    }

    private static void ExtractClaims(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            DisplayName =
                jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value ??
                jwt.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value ??
                jwt.Claims.FirstOrDefault(c => c.Type == "emails")?.Value ??
                jwt.Claims.FirstOrDefault(c => c.Type == "upn")?.Value ??
                "Unknown User";
        }
        catch
        {
            DisplayName = "Unknown User";
        }
    }
}