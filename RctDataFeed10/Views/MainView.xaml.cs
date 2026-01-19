// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Identity.Client;
using RctDataFeed10.MSALClient;

namespace RctDataFeed10.Views;

public partial class MainView : ContentPage
{
    public MainView()
    {
        InitializeComponent();

#if WINDOWS
        if (PublicClientSingleton.Instance.MSALClientHelper.PublicClientApplication is null)
        {
            var win = Application.Current?.Windows.FirstOrDefault();
            var platformView = win?.Handler?.PlatformView;

            if (platformView is not null)
            {
                PlatformConfig.Instance.RedirectUri = MsalConfig.AzureAD.RedirectURI;
                PlatformConfig.Instance.ParentWindow = platformView;
                _ = PublicClientSingleton.Instance.MSALClientHelper.InitializePublicClientAppAsync();
            }
        }
#endif
#if ANDROID
        if (PublicClientSingleton.Instance.MSALClientHelper.PublicClientApplication is null)
        {
            PlatformConfig.Instance.RedirectUri = MsalConfig.AzureAD.AndroidRedirectUri;
            PlatformConfig.Instance.ParentWindow = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
            _ = PublicClientSingleton.Instance.MSALClientHelper.InitializePublicClientAppAsync();
        }
#endif
#if IOS
        if (PublicClientSingleton.Instance.MSALClientHelper.PublicClientApplication is null)
        {
            PlatformConfig.Instance.RedirectUri = MsalConfig.AzureAD.iOSRedirectUri;
            PlatformConfig.Instance.ParentWindow = PlatformConfig.Instance.ParentWindow;
            _ = PublicClientSingleton.Instance.MSALClientHelper.InitializePublicClientAppAsync();
        }
#endif

        _ = Dispatcher.DispatchAsync(async () =>
        {
            var cachedUserAccount =
                await PublicClientSingleton.Instance.MSALClientHelper.FetchSignedInUserFromCache();

            SignInButton.IsEnabled = cachedUserAccount is null;
            if (cachedUserAccount is not null)
            {
                await Shell.Current.GoToAsync("blazorview");
            }
        });
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        PublicClientSingleton.Instance.UseEmbedded = true;

        try
        {
            var helper = PublicClientSingleton.Instance.MSALClientHelper;

            if (helper.PublicClientApplication is null)
            {
                await helper.InitializePublicClientAppAsync();
            }

            var account = await helper.FetchSignedInUserFromCache();
            AuthenticationResult auth;

            if (account is not null)
            {
                auth = await helper.PublicClientApplication!
                    .AcquireTokenSilent(MsalConfig.ApiScopes, account)
                    .ExecuteAsync();
            }
            else
            {
                var interactive = helper.PublicClientApplication!
                    .AcquireTokenInteractive(MsalConfig.ApiScopes);

#if ANDROID
                interactive = interactive.WithParentActivityOrWindow(() => Microsoft.Maui.ApplicationModel.Platform.CurrentActivity);
#elif WINDOWS
                interactive = interactive.WithParentActivityOrWindow(PlatformConfig.Instance.ParentWindow);
#elif IOS
                interactive = interactive.WithParentActivityOrWindow(PlatformConfig.Instance.ParentWindow);
#endif

                if (PublicClientSingleton.Instance.UseEmbedded)
                    interactive = interactive.WithUseEmbeddedWebView(true);

                auth = await interactive.ExecuteAsync();
            }

            // Acquire Graph scope (User.Read) as well for profile
            var combinedScopes = MsalConfig.ApiScopes
                .Concat(new[] { "User.Read" })
                .Distinct()
                .ToArray();

            account ??= await helper.FetchSignedInUserFromCache();
            if (account is not null)
            {
                try
                {
                    await helper.PublicClientApplication!
                        .AcquireTokenSilent(combinedScopes, account)
                        .ExecuteAsync();
                }
                catch (MsalUiRequiredException)
                {
                    var interactive2 = helper.PublicClientApplication!
                        .AcquireTokenInteractive(combinedScopes);

#if ANDROID
                    interactive2 = interactive2.WithParentActivityOrWindow(() => Microsoft.Maui.ApplicationModel.Platform.CurrentActivity);
#elif WINDOWS
                    interactive2 = interactive2.WithParentActivityOrWindow(PlatformConfig.Instance.ParentWindow);
#elif IOS
                    interactive2 = interactive2.WithParentActivityOrWindow(PlatformConfig.Instance.ParentWindow);
#endif

                    if (PublicClientSingleton.Instance.UseEmbedded)
                        interactive2 = interactive2.WithUseEmbeddedWebView(true);

                    await interactive2.ExecuteAsync();
                }
            }

            await MainThread.InvokeOnMainThreadAsync(() =>
                Shell.Current.GoToAsync("blazorview"));
        }
        catch (MsalClientException ex) when (ex.ErrorCode == MsalError.AuthenticationCanceledError)
        {
            await DisplayAlert("Login failed", "User cancelled sign in.", "OK");
        }
        catch (MsalServiceException ex)
        {
            await DisplayAlert("Login failed", ex.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Unexpected error", ex.Message, "OK");
        }
    }

    protected override bool OnBackButtonPressed() => true;
}