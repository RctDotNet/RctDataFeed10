// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Identity.Client;
#if ANDROID || IOS
using Microsoft.Identity.Client.Broker;
#endif
#if WINDOWS
    using Microsoft.Identity.Client.Desktop;
#endif
using Microsoft.Identity.Client.Extensions.Msal;
using Microsoft.IdentityModel.Abstractions;

using System.Diagnostics;

namespace RctDataFeed10.MSALClient;

public class MSALClientHelper
{
    public AzureADConfig AzureADConfig;
    public AuthenticationResult? AuthResult { get; private set; }
    public bool IsBrokerInitialized { get; private set; }
    public IPublicClientApplication? PublicClientApplication { get; private set; }
    public bool UseEmbedded { get; set; } = false;

    private PublicClientApplicationBuilder? PublicClientApplicationBuilder;

    public static readonly string KeyChainServiceName = "Rectron.RctDataFeed";
    public static readonly string KeyChainAccountName = "MSALCache";
    public static readonly string LinuxKeyRingSchema = "com.rectron.msaltokencache";
    public static readonly string LinuxKeyRingCollection = MsalCacheHelper.LinuxKeyRingDefaultCollection;
    public static readonly string LinuxKeyRingLabel = "MSAL token cache for RctDataFeed.";
    public static readonly KeyValuePair<string, string> LinuxKeyRingAttr1 = new("Version", "1");
    public static readonly KeyValuePair<string, string> LinuxKeyRingAttr2 = new("ProductGroup", "Rectron");

    private static string PCANotInitializedExceptionMessage =
        "The PublicClientApplication needs to be initialized before calling this method. Use InitializePublicClientAppAsync() or InitializePublicClientAppForWAMBrokerAsync() first.";

    public MSALClientHelper(AzureADConfig azureADConfig)
    {
        AzureADConfig = azureADConfig;
        InitializePublicClientApplicationBuilder();
    }

    private void InitializePublicClientApplicationBuilder()
    {
        PublicClientApplicationBuilder = PublicClientApplicationBuilder.Create(AzureADConfig.ClientId)
            .WithAuthority(string.Format(AzureADConfig.Authority, AzureADConfig.TenantId))
            .WithExperimentalFeatures()
            .WithLogging(new IdentityLogger(EventLogLevel.Warning), enablePiiLogging: false)
            .WithClientCapabilities(new[] { "cp1" })
            .WithIosKeychainSecurityGroup("com.microsoft.adalcache")
#if WINDOWS
            .WithWindowsEmbeddedBrowserSupport()
#endif
            ;
    }

    public async Task<IAccount> InitializePublicClientAppAsync()
    {
        this.PublicClientApplication = this.PublicClientApplicationBuilder
            .WithRedirectUri(PlatformConfig.Instance.RedirectUri)
            .WithParentActivityOrWindow(() => PlatformConfig.Instance.ParentWindow) // add for Android
            .Build();

        await AttachTokenCache();
        return await FetchSignedInUserFromCache().ConfigureAwait(false);
    }

    public async Task<IAccount> InitializePublicClientAppForWAMBrokerAsync()
    {
        // Start the builder
        var builder = this.PublicClientApplicationBuilder
            .WithRedirectUri(PlatformConfig.Instance.RedirectUri);

#if ANDROID || IOS
        // Mobile broker - Use None for operating system since mobile broker handles it internally
        builder = Microsoft.Identity.Client.Broker.BrokerExtension.WithBroker(builder, new BrokerOptions(BrokerOptions.OperatingSystems.None));
#endif

#if WINDOWS
        // Explicitly use the Windows WAM extension to avoid ambiguity
        builder = Microsoft.Identity.Client.Desktop.WamExtension.WithBroker(
            builder,
            new BrokerOptions(BrokerOptions.OperatingSystems.Windows));
#endif

        this.PublicClientApplication = builder
            .WithParentActivityOrWindow(() => PlatformConfig.Instance.ParentWindow)
            .Build();

        this.IsBrokerInitialized = true;

        await AttachTokenCache();
        return await FetchSignedInUserFromCache().ConfigureAwait(false);
    }

    private async Task<IEnumerable<IAccount>> AttachTokenCache()
    {
        if (DeviceInfo.Current.Platform != DevicePlatform.WinUI || PublicClientApplication is null)
        {
            return Enumerable.Empty<IAccount>();
        }

        var storageProperties = new StorageCreationPropertiesBuilder(
                AzureADConfig.CacheFileName,
                AzureADConfig.CacheDir)
            .Build();

        var cacheHelper = await MsalCacheHelper.CreateAsync(storageProperties);
        cacheHelper.RegisterCache(PublicClientApplication.UserTokenCache);

        return await PublicClientApplication.GetAccountsAsync().ConfigureAwait(false);
    }

    public async Task<string> SignInUserAndAcquireAccessToken(string[] scopes)
    {
        Exception<NullReferenceException>.ThrowOn(() => this.PublicClientApplication == null, PCANotInitializedExceptionMessage);

        var existingUser = await FetchSignedInUserFromCache().ConfigureAwait(false);

        try
        {
            // 1. Try to sign-in the previously signed-in account
            if (existingUser != null)
            {
                this.AuthResult = await this.PublicClientApplication
                    .AcquireTokenSilent(scopes, existingUser)
                    .ExecuteAsync()
                    .ConfigureAwait(false);
            }
            else
            {
                if (this.IsBrokerInitialized)
                {
                    Console.WriteLine("No accounts found in the cache. Trying Window's default account.");

                    this.AuthResult = await this.PublicClientApplication
                        .AcquireTokenSilent(scopes, Microsoft.Identity.Client.PublicClientApplication.OperatingSystemAccount)
                        .ExecuteAsync()
                        .ConfigureAwait(false);
                }
                else
                {
                    this.AuthResult = await SignInUserInteractivelyAsync(scopes);
                }
            }
        }
        catch (MsalUiRequiredException ex)
        {
            // A MsalUiRequiredException happened on AcquireTokenSilentAsync. This indicates you need to call AcquireTokenInteractive to acquire a token interactively
            Debug.WriteLine($"MsalUiRequiredException: {ex.Message}");

            this.AuthResult = await this.PublicClientApplication
                .AcquireTokenInteractive(scopes)
                .WithLoginHint(existingUser?.Username ?? String.Empty)
                .ExecuteAsync()
                .ConfigureAwait(false);
        }
        catch (MsalException msalEx)
        {
            Debug.WriteLine($"Error Acquiring Token interactively:{Environment.NewLine}{msalEx}");
            throw msalEx;
        }

        return this.AuthResult.AccessToken;
    }

    public async Task<String> SignInUserAndAcquireAccessToken(string[] scopes, string extraclaims)
    {
        Exception<NullReferenceException>.ThrowOn(() =>
            this.PublicClientApplication == null, PCANotInitializedExceptionMessage);

        try
        {
            // Send the user to Azure AD for re-authentication as a silent acquisition wont resolve any CAE scenarios like an extra claims request
            this.AuthResult = await this.PublicClientApplication
                .AcquireTokenInteractive(scopes)
                    .WithClaims(extraclaims)
                    .ExecuteAsync()
                    .ConfigureAwait(false);
        }
        catch (MsalException msalEx)
        {
            Debug.WriteLine($"Error Acquiring Token:{Environment.NewLine}{msalEx}");
        }

        return this.AuthResult.AccessToken;
    }

    public async Task<AuthenticationResult> SignInUserInteractivelyAsync(string[] scopes, IAccount existingAccount = null)
    {
        Exception<NullReferenceException>.ThrowOn(() =>
            this.PublicClientApplication == null, PCANotInitializedExceptionMessage);

        if (this.PublicClientApplication == null)
            throw new NullReferenceException();

        // If the operating system has UI
        if (this.PublicClientApplication.IsUserInteractive())
        {
            if (PublicClientSingleton.Instance.UseEmbedded)
            {
                return await this.PublicClientApplication
                    .AcquireTokenInteractive(scopes)
                    .WithLoginHint(existingAccount?.Username ?? String.Empty)
                    .WithUseEmbeddedWebView(true)
                    .WithParentActivityOrWindow(PlatformConfig.Instance.ParentWindow)
                    .ExecuteAsync()
                    .ConfigureAwait(false);
            }
            else
            {
                SystemWebViewOptions systemWebViewOptions = new SystemWebViewOptions();
#if IOS
                // Hide the privacy prompt in iOS
                systemWebViewOptions.iOSHidePrivacyPrompt = true;
#endif
                return await this.PublicClientApplication
                    .AcquireTokenInteractive(scopes)
                    .WithLoginHint(existingAccount?.Username ?? string.Empty)
                    .WithSystemWebViewOptions(systemWebViewOptions)
                    .WithParentActivityOrWindow(() => PlatformConfig.Instance.ParentWindow) // lambda for safety
                    .ExecuteAsync()
                    .ConfigureAwait(false);
            }
        }

        return await this.PublicClientApplication.AcquireTokenWithDeviceCode(scopes, (dcr) =>
        {
            Console.WriteLine(dcr.Message);
            return Task.CompletedTask;
        }).ExecuteAsync().ConfigureAwait(false);
    }

    public async Task SignOutUserAsync()
    {
        var existingUser = await FetchSignedInUserFromCache().ConfigureAwait(false);
        await SignOutUserAsync(existingUser).ConfigureAwait(false);
    }

    public async Task SignOutUserAsync(IAccount? user)
    {
        if (user == null || PublicClientApplication == null) return;
        await PublicClientApplication.RemoveAsync(user).ConfigureAwait(false);
    }

    public async Task<IAccount> FetchSignedInUserFromCache()
    {
        Exception<NullReferenceException>.ThrowOn(() =>
            this.PublicClientApplication == null, PCANotInitializedExceptionMessage);

        // get accounts from cache
        IEnumerable<IAccount> accounts =
                await this.PublicClientApplication.GetAccountsAsync().ConfigureAwait(false);

        if (accounts.Count() > 1)
        {
            foreach (var acc in accounts)
            {
                await this.PublicClientApplication.RemoveAsync(acc);
            }

            return null;
        }

        return accounts.SingleOrDefault();
    }
}