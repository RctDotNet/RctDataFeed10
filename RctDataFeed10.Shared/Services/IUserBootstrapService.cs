namespace RctDataFeed10.Shared.Services
{
    public interface IUserBootstrapService
    {
        Task EnsureUserLoadedAsync(CancellationToken cancellationToken = default);
    }
}