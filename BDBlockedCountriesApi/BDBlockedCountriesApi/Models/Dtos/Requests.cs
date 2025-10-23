namespace BDBlockedCountriesApi.Models.Dtos
{
    public record AddBlockedCountryRequest(string CountryCode);
    public record TemporalBlockRequest(string CountryCode, int DurationMinutes);
}
