namespace WebApp.Services.Notification
{
    public interface IConnectionsTracker
    {
        ValueTask<IReadOnlyCollection<string>> GetConnectionsForUserAsync(
            int userId,
            CancellationToken cancellationToken = default);

        ValueTask AddConnectionForUserAsync(
            int userId,
            string connectionId,
            CancellationToken cancellationToken = default);

        ValueTask RemoveConnectionForUserAsync(
            int userId,
            string connectionId,
            CancellationToken cancellationToken = default);
    }
}
