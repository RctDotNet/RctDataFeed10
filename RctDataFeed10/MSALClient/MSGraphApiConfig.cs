// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace RctDataFeed10.MSALClient;

public class MSGraphApiConfig
{
    public string MSGraphBaseUrl { get; set; }

    public string Scopes { get; set; }

    public string[] ScopesArray
    {
        get
        {
            return Scopes.Split(' ');
        }
    }
}