using BDBlockedCountriesApi.Models.Dtos;
using System.Collections.Concurrent;

namespace BDBlockedCountriesApi.Repositories
{
    public class InMemoryBlockedAttemptsLogRepository : IBlockedAttemptsLogRepository
    {
        private readonly ConcurrentQueue<BlockedAttemptLog> _queue = new();


        public void Add(BlockedAttemptLog log)
        {
            _queue.Enqueue(log);
            // Optional cap to prevent unbounded growth
            while (_queue.Count > 20000 && _queue.TryDequeue(out _)) { }
        }

        public IEnumerable<BlockedAttemptLog> GetAll()
        {
            return _queue.ToArray().OrderByDescending(x => x.TimestampUtc);
        }
    }
}
