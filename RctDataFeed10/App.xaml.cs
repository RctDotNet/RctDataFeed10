// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.namespace RctDataFeed10

namespace RctDataFeed10;

public partial class App : Application
{
    public IServiceProvider Services { get; }

    public App(IServiceProvider services)
    {
        Services = services;
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell());

#if WINDOWS
        window.HandlerChanged += async (_, __) =>
        {
            if (window.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
            {
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
                RctDataFeed10.MSALClient.PlatformConfig.Instance.ParentWindow = hwnd;
                RctDataFeed10.MSALClient.PlatformConfig.Instance.RedirectUri = "http://localhost";

                var helper = RctDataFeed10.MSALClient.PublicClientSingleton.Instance.MSALClientHelper;
                if (helper.PublicClientApplication is null)
                {
                    await helper.InitializePublicClientAppAsync().ConfigureAwait(false);
                }
            }
        };
#endif
        return window;
    }
}
