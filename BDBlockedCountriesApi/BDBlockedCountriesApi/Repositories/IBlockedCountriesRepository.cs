using BDBlockedCountriesApi.Models.Dtos;

namespace BDBlockedCountriesApi.Repositories
{
    public interface IBlockedCountriesRepository
    {
        bool TryAdd(BlockedCountry country); // returns false if exists
        bool TryRemove(string countryCode, out BlockedCountry removed);
        IEnumerable<BlockedCountry> GetAll();
        bool Exists(string countryCode);
        IEnumerable<BlockedCountry> GetTemporalExpired(DateTime nowUtc);
    }
}
