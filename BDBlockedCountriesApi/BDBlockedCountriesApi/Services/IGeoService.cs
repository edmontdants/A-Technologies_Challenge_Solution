using BDBlockedCountriesApi.Models.Dtos;

namespace BDBlockedCountriesApi.Services
{
    public interface IGeoService
    {
        Task<IpLookupResponse> LookupIpAsync(string ip, CancellationToken ct = default);
    }
}
