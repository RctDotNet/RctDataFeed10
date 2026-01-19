using RctDataFeed10.Shared.Services;

namespace RctDataFeed10.Services
{
    // MAUI-side implementation
    public class GetCurrentUserService : IGetCurrentUserService
    {
        private readonly object _lock = new();
        private CurrentUser _current = new();

        public CurrentUser Current
        {
            get
            {
                lock (_lock)
                {
                    return _current;
                }
            }
        }

        public event Action<CurrentUser>? Changed;

        public void Set(CurrentUser user)
        {
            if (user is null) return;
            lock (_lock)
            {
                _current = user;
            }
            Changed?.Invoke(_current);
        }
    }
}