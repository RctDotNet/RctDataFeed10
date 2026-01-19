// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace RctDataFeed10.MSALClient;

public class AzureADConfig
{
    public string Authority { get; set; }

    public string ClientId { get; set; }

    public string TenantId { get; set; }

    public string AppIdUri { get; set; }

    public string RedirectURI { get; set; }

    public string CacheFileName { get; set; }

    public string CacheDir { get; set; }

    public string AndroidRedirectUri { get; set; }

    public string iOSRedirectUri { get; set; }
}