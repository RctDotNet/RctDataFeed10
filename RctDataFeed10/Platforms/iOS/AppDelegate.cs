// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Foundation;

using RctDataFeed10.MSALClient;

using Microsoft.Identity.Client;
using Microsoft.Maui;

using UIKit;

namespace RctDataFeed10;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    private const string iOSRedirectURI = "msal2fd808ff-d808-43a3-be34-93302e7756c3://auth"; // TODO - Replace with your redirectURI
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        // configure platform specific params
        PlatformConfig.Instance.RedirectUri = PublicClientSingleton.Instance.MSALClientHelper.AzureADConfig.iOSRedirectUri;

        // Initialize MSAL and platformConfig is set
        IAccount existinguser = Task.Run(async () => await PublicClientSingleton.Instance.MSALClientHelper.InitializePublicClientAppAsync()).Result;

        return base.FinishedLaunching(application, launchOptions);
    }
}
