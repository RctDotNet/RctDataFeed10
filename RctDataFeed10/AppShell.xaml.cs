// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using RctDataFeed10.Views;

namespace RctDataFeed10;

public partial class AppShell : Shell
{
    public AppShell()
    {
        Routing.RegisterRoute("mainview", typeof(MainView));
        Routing.RegisterRoute("blazorview", typeof(BlazorView));
        InitializeComponent();
    }
}