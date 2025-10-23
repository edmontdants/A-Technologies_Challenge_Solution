namespace BDBlockedCountriesApi.Models.Dtos
{
    public record BlockedCountry
    {
        public string CountryCode { get; init; } = string.Empty; // Alpha-2 uppercase
        public string CountryName { get; init; } = string.Empty;
        public bool IsTemporal { get; init; } = false;
        public DateTime? ExpiresAtUtc { get; init; } // for temporal blocks
    }
}
