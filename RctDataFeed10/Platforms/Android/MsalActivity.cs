// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Android.App;
using Android.Content;

using Microsoft.Identity.Client;
namespace RctDataFeed10;

[Activity(Exported = true)]
[IntentFilter(new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryBrowsable, Intent.CategoryDefault },
    DataHost = "auth",
    DataScheme = "msal2fd808ff-d808-43a3-be34-93302e7756c3")]
public class MsalActivity : BrowserTabActivity
{
}
