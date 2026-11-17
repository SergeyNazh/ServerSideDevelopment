namespace WebApp.Services.Notification
{
    internal sealed class HubConnectionsTracker : IConnectionsTracker
    {
        private readonly Dictionary<int, List<string>> _connections = [];
        private readonly SemaphoreSlim _asyncLock = new(1, 1);

        public async ValueTask AddConnectionForUserAsync(
            int userId, 
            string connectionId, 
            CancellationToken cancellationToken = default)
        {
            await _asyncLock.WaitAsync(cancellationToken);

            try
            {
                if (!_connections.TryGetValue(userId, out List<string>? connections))
                {
                    connections = [];
                    _connections[userId] = connections;
                }

                connections.Add(connectionId);
            }
            finally
            {
                _asyncLock.Release();
            }
        }

        public async ValueTask<IReadOnlyCollection<string>> GetConnectionsForUserAsync(
            int userId, 
            CancellationToken cancellationToken = default)
        {
            await _asyncLock.WaitAsync(cancellationToken);

            try
            {
                if (!_connections.TryGetValue(userId, out List<string>? connections))
                    return [];

                return connections.ToArray();
            }
            finally
            {
                _asyncLock.Release();
            }
        }

        public async ValueTask RemoveConnectionForUserAsync(
            int userId, 
            string connectionId, 
            CancellationToken cancellationToken = default)
        {
            await _asyncLock.WaitAsync(cancellationToken);

            try
            {
                if (!_connections.TryGetValue(userId, out List<string>? connections))
                    return;

                connections.Remove(connectionId);

                if (connections.Count == 0)
                    _connections.Remove(userId);
            }
            finally
            {
                _asyncLock.Release();
            }
        }
    }
}
