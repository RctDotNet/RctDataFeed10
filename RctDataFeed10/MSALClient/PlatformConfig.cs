// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace RctDataFeed10.MSALClient;

public sealed class PlatformConfig
{
    private PlatformConfig() { }

    public static PlatformConfig Instance { get; } = new();

    public string? RedirectUri { get; set; }
#if WINDOWS || IOS || ANDROID
    public object? ParentWindow { get; set; } // WinUI HWND or MAUI activity/window
#endif
}