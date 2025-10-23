using BDBlockedCountriesApi.Models.Dtos;

namespace BDBlockedCountriesApi.Repositories
{
    public interface IBlockedAttemptsLogRepository
    {
        void Add(BlockedAttemptLog log);
        IEnumerable<BlockedAttemptLog> GetAll();
    }
}
