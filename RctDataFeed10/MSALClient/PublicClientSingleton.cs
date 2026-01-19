// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Identity.Client;
using System.Runtime.CompilerServices;

namespace RctDataFeed10.MSALClient;

public class PublicClientSingleton
{
    public static PublicClientSingleton Instance { get; private set; } = new PublicClientSingleton();

    public MSALClientHelper MSALClientHelper { get; }

    public MSGraphHelper MSGraphHelper { get; }

    public bool UseEmbedded { get; set; } = false;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private PublicClientSingleton()
    {
        var azureADConfig = MsalConfig.AzureAD;
        this.MSALClientHelper = new MSALClientHelper(azureADConfig);

        var graphApiConfig = MsalConfig.MSGraphApi;
        this.MSGraphHelper = new MSGraphHelper(graphApiConfig, this.MSALClientHelper);
    }

    public async Task<string> AcquireTokenSilentAsync()
    {
        return await this.AcquireTokenSilentAsync(this.GetScopes()).ConfigureAwait(false);
    }

    public async Task<string> AcquireTokenSilentAsync(string[] scopes)
    {
        return await this.MSALClientHelper.SignInUserAndAcquireAccessToken(scopes).ConfigureAwait(false);
    }

    internal async Task<AuthenticationResult> AcquireTokenInteractiveAsync(string[] scopes)
    {
        this.MSALClientHelper.UseEmbedded = this.UseEmbedded;
        return await this.MSALClientHelper.SignInUserInteractivelyAsync(scopes).ConfigureAwait(false);
    }

    internal async Task SignOutAsync()
    {
        MSGraphHelper.ResetGraphClientService();
        await this.MSALClientHelper.SignOutUserAsync().ConfigureAwait(false);
    }

    internal string[] GetScopes()
    {
        return this.MSGraphHelper.MSGraphApiConfig.ScopesArray;
    }
}