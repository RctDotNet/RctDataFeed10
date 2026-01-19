using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using RctDataFeed10.Shared.Services;

namespace RctDataFeed10.Services;

// Ensure it is safe for multiple scopes
public sealed class MsalAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IGetCurrentUserService _currentUserService;
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    public MsalAuthenticationStateProvider(IGetCurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
        _currentUserService.Changed += _ => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var u = _currentUserService.Current;
        if (string.IsNullOrWhiteSpace(u.DisplayName))
            return Task.FromResult(new AuthenticationState(Anonymous));

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, u.DisplayName)
        };
        if (!string.IsNullOrWhiteSpace(u.Email))
            claims.Add(new Claim(ClaimTypes.Email, u.Email));

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "MSAL"));
        return Task.FromResult(new AuthenticationState(principal));
    }
}