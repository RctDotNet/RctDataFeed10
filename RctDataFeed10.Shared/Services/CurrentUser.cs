namespace RctDataFeed10.Shared.Services
{
    public class CurrentUser
    {
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public byte[]? PhotoBytes { get; set; }
        public string? PhotoContentType { get; set; } = "image/jpeg";
    }

    public interface IGetCurrentUserService
    {
        CurrentUser Current { get; }
        void Set(CurrentUser user);
        event Action<CurrentUser>? Changed;
    }
}