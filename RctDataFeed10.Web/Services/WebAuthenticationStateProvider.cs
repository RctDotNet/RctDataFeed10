using Microsoft.AspNetCore.Components.Authorization;
using RctDataFeed10.Shared.Services;
using System.Security.Claims;

namespace RctDataFeed10.Web.Services;

/// <summary>
/// AuthenticationStateProvider for Blazor Web App that bridges ASP.NET Core
/// authentication state to the shared IGetCurrentUserService for Blazor components.
/// </summary>
public class WebAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IGetCurrentUserService _currentUserService;

    public WebAuthenticationStateProvider(
        IHttpContextAccessor httpContextAccessor,
        IGetCurrentUserService currentUserService)
    {
        _httpContextAccessor = httpContextAccessor;
        _currentUserService = currentUserService;

        // Subscribe to changes in CurrentUser to notify Blazor components
        _currentUserService.Changed += OnCurrentUserChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        
        if (httpContext?.User?.Identity?.IsAuthenticated == true)
        {
            var principal = httpContext.User;
            return Task.FromResult(new AuthenticationState(principal));
        }

        // Return anonymous user if not authenticated
        var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
        return Task.FromResult(new AuthenticationState(anonymousUser));
    }

    /// <summary>
    /// Called when CurrentUser changes to notify Blazor components to re-render.
    /// </summary>
    private void OnCurrentUserChanged(CurrentUser user)
    {
        // Notify Blazor components that authentication state has changed
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
