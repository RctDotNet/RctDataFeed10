namespace RctDataFeed10.Shared.Services
{
    public interface IPlatformAuthService
    {
        Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
        Task SignOutAndNavigateAsync();
        Task NavigateToSignInAsync();

        // Added: allow web implementation to copy claims into CurrentUserService
        void PopulateFromClaims(System.Security.Claims.ClaimsPrincipal principal);
    }
}