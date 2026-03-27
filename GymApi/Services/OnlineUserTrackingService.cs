using System.Collections.Concurrent;

namespace GymApi.Services
{
    public class OnlineUserTrackingService
    {
        private readonly ConcurrentDictionary<string, string> _connections = new();

        public void UserConnected(string connectionId, string userId)
        {
            _connections.TryAdd(connectionId, userId);
        }

        public void UserDisconnected(string connectionId)
        {
            _connections.TryRemove(connectionId, out _);
        }

        public int GetOnlineCount()
        {
            return _connections.Values.Distinct().Count();
        }

        /// <summary>
        /// All SignalR connection ids currently associated with the given user (e.g. multiple tabs).
        /// </summary>
        public IReadOnlyList<string> GetConnectionIdsForUser(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return [];
            }

            return _connections
                .Where(kv => kv.Value == userId)
                .Select(kv => kv.Key)
                .ToArray();
        }

        public IReadOnlyList<string> GetConnectionIdsForUsers(IEnumerable<string> userIds)
        {
            var idSet = new HashSet<string>(userIds);
            return _connections
                .Where(kv => idSet.Contains(kv.Value))
                .Select(kv => kv.Key)
                .ToArray();
        }
    }
}
