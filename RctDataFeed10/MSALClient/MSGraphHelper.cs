// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Identity.Client;

using System.Net;
using System.Net.Http.Headers;

namespace RctDataFeed10.MSALClient;

public class MSGraphHelper
{
    public readonly MSGraphApiConfig MSGraphApiConfig;

    public MSALClientHelper MSALClient { get; }
    private GraphServiceClient _graphServiceClient;

    private string[] GraphScopes;
    private string MSGraphBaseUrl = "https://graph.microsoft.com/v1.0";

    public MSGraphHelper(MSGraphApiConfig graphApiConfig, MSALClientHelper msalClientHelper)
    {
        if (msalClientHelper == null)
        {
            throw new ArgumentNullException(nameof(msalClientHelper));
        }
        this.MSGraphApiConfig = graphApiConfig;

        this.MSALClient = msalClientHelper;
        this.GraphScopes = this.MSGraphApiConfig.ScopesArray;
        this.MSGraphBaseUrl = this.MSGraphApiConfig.MSGraphBaseUrl;
    }

    public async Task<User> GetMeAsync()
    {
        if (this._graphServiceClient == null)
        {
            await SignInAndInitializeGraphServiceClient();
        }

        User graphUser = null;

        // Call /me Api

        try
        {
            graphUser = await _graphServiceClient.Me.GetAsync();
        }
        catch (ServiceException ex) when (ex.Message.Contains("Continuous access evaluation resulted in claims challenge"))
        {
            this._graphServiceClient = await SignInAndInitializeGraphServiceClientPostCAE(ex);

            // Call the /me endpoint of Graph again with a fresh token
            graphUser = await _graphServiceClient.Me.GetAsync();
        }
        return graphUser;
    }

    public async Task<Stream> GetMyPhotoAsync()
    {
        if (this._graphServiceClient == null)
        {
            await SignInAndInitializeGraphServiceClient();
        }

        try
        {
            using var raw = await _graphServiceClient.Me.Photo.Content.GetAsync().ConfigureAwait(false);
            if (raw is null)
            {
                return Stream.Null;
            }

            var ms = new MemoryStream();
            await raw.CopyToAsync(ms).ConfigureAwait(false);
            ms.Position = 0;
            return ms;
        }
        catch (ServiceException ex) when (ex.Message.Contains("Continuous access evaluation resulted in claims challenge"))
        {
            this._graphServiceClient = await SignInAndInitializeGraphServiceClientPostCAE(ex).ConfigureAwait(false);
            using var raw = await _graphServiceClient.Me.Photo.Content.GetAsync().ConfigureAwait(false);
            if (raw is null)
            {
                return Stream.Null;
            }

            var ms = new MemoryStream();
            await raw.CopyToAsync(ms).ConfigureAwait(false);
            ms.Position = 0;
            return ms;
        }
        catch (ServiceException ex) when (
            ex.Message?.IndexOf("itemNotFound", StringComparison.OrdinalIgnoreCase) >= 0 ||
            ex.Message?.IndexOf("404", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Stream.Null; 
        }
    }

    public void ResetGraphClientService()
    {
        _graphServiceClient = null;
    }

    private async Task<GraphServiceClient> SignInAndInitializeGraphServiceClient()
    {
        string token = await this.MSALClient.SignInUserAndAcquireAccessToken(this.GraphScopes);
        return InitializeGraphServiceClientAsync(token);
    }

    private async Task<GraphServiceClient> SignInAndInitializeGraphServiceClientPostCAE(ServiceException ex)
    {
        var claimChallenge = WwwAuthenticateParameters.GetClaimChallengeFromResponseHeaders(ex.ResponseHeaders);

        string token = await this.MSALClient.SignInUserAndAcquireAccessToken(this.GraphScopes, claimChallenge);
        return InitializeGraphServiceClientAsync(token);
    }

    private GraphServiceClient InitializeGraphServiceClientAsync(string token)
    {
        HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        this._graphServiceClient = new GraphServiceClient(client);

        return this._graphServiceClient;
    }
}