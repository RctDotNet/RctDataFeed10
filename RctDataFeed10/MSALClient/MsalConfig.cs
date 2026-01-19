namespace RctDataFeed10.MSALClient;

public static class MsalConfig
{
    // Updated to use new Azure AD application details
    public static AzureADConfig AzureAD => new AzureADConfig
    {
        Authority = "https://login.microsoftonline.com/{0}",
        TenantId = "c5ebcff3-b826-40a7-90e0-33e7969207ee",
        ClientId = "c02ee8a1-c0f0-4bc0-8962-16844decc433",          // New ClientId
        AppIdUri = "api://c02ee8a1-c0f0-4bc0-8962-16844decc433",
        RedirectURI = "http://localhost",                              // MAUI (WinUI / Desktop)
        AndroidRedirectUri = "msalc02ee8a1-c0f0-4bc0-8962-16844decc433://auth",
        iOSRedirectUri = "msalc02ee8a1-c0f0-4bc0-8962-16844decc433://auth",
        CacheFileName = "msal_cache.dat",
        CacheDir = Microsoft.Maui.Storage.FileSystem.AppDataDirectory
    };

    // RESTORED: Graph API configuration needed by PublicClientSingleton / MSGraphHelper
    public static MSGraphApiConfig MSGraphApi => new MSGraphApiConfig
    {
        MSGraphBaseUrl = "https://graph.microsoft.com/v1.0",
        Scopes = "User.Read"
    };

    // Delegated API scopes for your protected backend
    public static string[] ApiScopes => new[]
    {
        // For delegated permission, use: api://<clientId>/<scopeName>
        "api://c02ee8a1-c0f0-4bc0-8962-16844decc433/API.Access"
        // If you later define multiple scopes, add them here.
    };
}