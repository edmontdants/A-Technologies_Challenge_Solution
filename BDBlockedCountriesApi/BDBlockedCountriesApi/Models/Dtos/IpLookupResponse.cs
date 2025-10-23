namespace BDBlockedCountriesApi.Models.Dtos
{
    public record IpLookupResponse
    {
        public string Ip { get; init; }
        public string CountryCode { get; init; }
        public string CountryName { get; init; }
        public string Isp { get; init; }
        // add other fields you need
    }
}
