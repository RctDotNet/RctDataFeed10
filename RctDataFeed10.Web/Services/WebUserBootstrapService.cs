using RctDataFeed10.Shared.Services;
using Microsoft.Identity.Web;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using System.Net.Http.Headers;

namespace RctDataFeed10.Web.Services
{
    /// <summary>
    /// Web implementation that fetches user profile and photo from Microsoft Graph
    /// using ITokenAcquisition, matching MAUI's UserBootstrapService functionality.
    /// </summary>
    public sealed class WebUserBootstrapService : IUserBootstrapService
    {
        private readonly IGetCurrentUserService _currentUser;
        private readonly ITokenAcquisition _tokenAcquisition;
        private static readonly string[] GraphScopes = { "User.Read" };

        public WebUserBootstrapService(
            IGetCurrentUserService currentUser,
            ITokenAcquisition tokenAcquisition)
        {
            _currentUser = currentUser;
            _tokenAcquisition = tokenAcquisition;
        }

        public async Task EnsureUserLoadedAsync(CancellationToken cancellationToken = default)
        {
            // If user profile AND photo are already loaded, skip
            if (!string.IsNullOrWhiteSpace(_currentUser.Current.DisplayName) && 
                _currentUser.Current.PhotoBytes != null)
                return;

            try
            {
                // Acquire token for Microsoft Graph
                var token = await _tokenAcquisition.GetAccessTokenForUserAsync(GraphScopes);
                
                // Create GraphServiceClient with the token
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var graphClient = new GraphServiceClient(httpClient);

                // Fetch user profile
                var user = await graphClient.Me.GetAsync(cancellationToken: cancellationToken);
                
                if (user != null)
                {
                    byte[]? photoBytes = null;
                    string? photoContentType = null;

                    // Try to fetch user photo
                    try
                    {
                        using var photoStream = await graphClient.Me.Photo.Content.GetAsync(cancellationToken: cancellationToken);
                        if (photoStream != null)
                        {
                            using var ms = new MemoryStream();
                            await photoStream.CopyToAsync(ms, cancellationToken);
                            photoBytes = ms.ToArray();
                            photoContentType = "image/jpeg"; // Default content type
                        }
                    }
                    catch (ServiceException ex) when (
                        ex.Message?.Contains("itemNotFound", StringComparison.OrdinalIgnoreCase) == true ||
                        ex.Message?.Contains("404", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        // User has no photo, continue without it
                    }
                    catch
                    {
                        // Swallow photo fetch errors, proceed with profile data
                    }

                    // Populate CurrentUser with profile data (always update to ensure photo is included)
                    _currentUser.Set(new CurrentUser
                    {
                        DisplayName = user.DisplayName ?? _currentUser.Current.DisplayName ?? string.Empty,
                        Email = user.Mail ?? user.UserPrincipalName ?? _currentUser.Current.Email ?? string.Empty,
                        PhotoBytes = photoBytes,
                        PhotoContentType = photoContentType
                    });
                }
            }
            catch (MicrosoftIdentityWebChallengeUserException)
            {
                // Token acquisition requires interactive login - let the flow handle it
                // Don't throw, just return and let the sign-in mechanism handle it
            }
            catch
            {
                // Swallow other errors - remain in loading state until sign-in completed
            }
        }
    }
}
