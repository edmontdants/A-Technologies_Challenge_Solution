using BDBlockedCountriesApi.Models.Dtos;

namespace BDBlockedCountriesApi.Services
{
    public class IpApiCoGeoService : IGeoService
    {
        private readonly IHttpClientFactory _factory;
        private readonly ILogger<IpApiCoGeoService> _log;
        public IpApiCoGeoService(IHttpClientFactory factory, ILogger<IpApiCoGeoService> log)
        {
            _factory = factory;
            _log = log;
        }
        public async Task<IpLookupResponse> LookupIpAsync(string ip, CancellationToken ct = default)
        {
            var client = _factory.CreateClient("IpApiCo");
            var target = string.IsNullOrWhiteSpace(ip) ? "json/" : $"{ip}/json/";
            using var res = await client.GetAsync(target, ct);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(ct);
                _log.LogWarning("Geo provider returned {Status} {Body}", res.StatusCode, body);
                throw new HttpRequestException($"Geo provider responded with {res.StatusCode}");
            }

            var doc = await res.Content.ReadFromJsonAsync<dynamic?>(cancellationToken: ct);
            if (doc == null) return new IpLookupResponse { Ip = ip };

            string? countryCode = doc.country_code;
            string? countryName = doc.country_name;
            string? realIp = doc.ip;
            string? isp = doc.org;

            return new IpLookupResponse
            {
                Ip = realIp ?? ip,
                CountryCode = countryCode?.ToUpperInvariant(),
                CountryName = countryName,
                Isp = isp
            };
        }
    }
}
