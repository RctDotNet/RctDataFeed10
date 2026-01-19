// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;

using Microsoft.Identity.Client;

using RctDataFeed10.MSALClient;

namespace RctDataFeed10;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        PlatformConfig.Instance.RedirectUri =
            $"msal{PublicClientSingleton.Instance.MSALClientHelper.AzureADConfig.ClientId}://auth";

        // Always keep current activity
        PlatformConfig.Instance.ParentWindow = this;

        // Prefer proper async (avoid Task.Run.Result)
        _ = InitializeMsalAsync();
    }

    private async Task InitializeMsalAsync()
    {
        await PublicClientSingleton.Instance.MSALClientHelper.InitializePublicClientAppAsync()
            .ConfigureAwait(false);
    }

    /// <summary>
    /// This is a callback to continue with the authentication
    /// Info about redirect URI: https://docs.microsoft.com/en-us/azure/active-directory/develop/msal-client-application-configuration#redirect-uri
    /// </summary>
    /// <param name="requestCode">request code </param>
    /// <param name="resultCode">result code</param>
    /// <param name="data">intent of the activity</param>
    protected override void OnActivityResult(int requestCode, [GeneratedEnum] Result resultCode, Intent data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        AuthenticationContinuationHelper.SetAuthenticationContinuationEventArgs(requestCode, resultCode, data);
    }
}
