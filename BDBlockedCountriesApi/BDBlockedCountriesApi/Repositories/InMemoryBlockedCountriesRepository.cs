using BDBlockedCountriesApi.Models.Dtos;
using System.Collections.Concurrent;

namespace BDBlockedCountriesApi.Repositories
{
    public class InMemoryBlockedCountriesRepository : IBlockedCountriesRepository
    {
        private readonly ConcurrentDictionary<string, BlockedCountry> _store = new();
        
        public bool TryAdd(BlockedCountry country)
        {
            var key = Normalize(country.CountryCode);
            return _store.TryAdd(key, country with { CountryCode = key });
        }
        public bool TryRemove(string countryCode, out BlockedCountry? removed)
        {
            var key = Normalize(countryCode);
            return _store.TryRemove(key, out removed);
        }
        
        public IEnumerable<BlockedCountry> GetAll()
        {
            return _store.Values.ToList();
        }

        public bool Exists(string countryCode)
        {
            return _store.ContainsKey(Normalize(countryCode));
        }

        public IEnumerable<BlockedCountry> GetTemporalExpired(DateTime nowUtc)
        {
            return _store.Values.Where(c => c.IsTemporal && c.ExpiresAtUtc.HasValue && c.ExpiresAtUtc.Value <= nowUtc).ToList();
        }

        private static string Normalize(string code) => (code ?? string.Empty).Trim().ToUpperInvariant();
    }
}
