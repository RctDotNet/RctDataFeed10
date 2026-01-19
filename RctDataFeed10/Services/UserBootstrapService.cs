using RctDataFeed10.MSALClient;
using RctDataFeed10.Shared.Services;
using Microsoft.Identity.Client;

namespace RctDataFeed10.Services
{
    // MAUI implementation – loads Graph profile into CurrentUserService if missing.
    public sealed class UserBootstrapService : IUserBootstrapService
    {
        private readonly IGetCurrentUserService _currentUser;

        public UserBootstrapService(IGetCurrentUserService currentUser)
        {
            _currentUser = currentUser;
        }

        public async Task EnsureUserLoadedAsync(CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrWhiteSpace(_currentUser.Current.DisplayName))
                return;

            try
            {
                // Acquire Graph scope if not already done.
                var helper = PublicClientSingleton.Instance.MSALClientHelper;
                var account = await helper.FetchSignedInUserFromCache().ConfigureAwait(false);
                if (account is null)
                    return; // Not signed in yet; UI will trigger sign-in.

                // Make sure we have a token for User.Read (Graph)
                var graphScopes = new[] { "User.Read" };
                try
                {
                    await helper.PublicClientApplication
                        .AcquireTokenSilent(graphScopes, account)
                        .ExecuteAsync(cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (MsalUiRequiredException)
                {
                    // Do not interactive here (avoid popup loop); return and let existing sign-in flow handle.
                    return;
                }

                var me = await PublicClientSingleton.Instance.MSGraphHelper.GetMeAsync().ConfigureAwait(false);
                if (me != null)
                {
                    _currentUser.Set(new CurrentUser
                    {
                        DisplayName = me.DisplayName,
                        Email = me.Mail ?? me.UserPrincipalName
                    });
                }
            }
            catch
            {
                // Swallow; remain in loading state until sign-in completed.
            }
        }
    }
}