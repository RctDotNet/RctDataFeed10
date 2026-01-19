using Microsoft.Identity.Client;

using RctDataFeed10.MSALClient;
using RctDataFeed10.Shared.Services;

namespace RctDataFeed10.Views;

public partial class BlazorView : ContentPage
{
    private readonly IGetCurrentUserService _currentUserService;

    public BlazorView()
    {
        InitializeComponent();
        // Resolve the service from the Maui host
        _currentUserService = ((App)Application.Current).Services.GetRequiredService<IGetCurrentUserService>();
        _ = GetUserInformationAsync();
    }

    private async Task GetUserInformationAsync()
    {
        try
        {
            var user = await PublicClientSingleton.Instance.MSGraphHelper.GetMeAsync();

            byte[]? photoBytes = null;
            try
            {
                var stream = await PublicClientSingleton.Instance.MSGraphHelper.GetMyPhotoAsync().ConfigureAwait(false);
                if (stream != Stream.Null && stream.CanRead)
                {
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms).ConfigureAwait(false);
                    photoBytes = ms.ToArray();
                }
            }
            catch
            {
                // Ignore photo retrieval issues; leave photoBytes null
            }

            var current = new CurrentUser
            {
                DisplayName = user.DisplayName,
                Email = user.Mail ?? user.UserPrincipalName,
                PhotoBytes = photoBytes
            };

            _currentUserService.Set(current);

            // If you later add UI elements, you could bind from service instead of direct assignment.
            //UserImage.Source = ImageSource.FromStream(() => new MemoryStream(photoBytes));
            //DisplayName.Text = current.DisplayName;
            //Email.Text = current.Email;
        }
        catch (MsalUiRequiredException)
        {
            await PublicClientSingleton.Instance.SignOutAsync();
            await Shell.Current.GoToAsync("mainview");
        }
    }

    protected override bool OnBackButtonPressed() { return true; }

    private async void SignOutButton_Clicked(object sender, EventArgs e)
    {
        await PublicClientSingleton.Instance.SignOutAsync();
        _currentUserService.Set(new CurrentUser()); // clear
        await Shell.Current.GoToAsync("mainview");
    }
}