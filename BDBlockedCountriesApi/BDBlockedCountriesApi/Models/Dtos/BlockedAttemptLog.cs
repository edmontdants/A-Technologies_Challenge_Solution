namespace BDBlockedCountriesApi.Models.Dtos
{
    public record BlockedAttemptLog
    {
        public string IpAddress { get; init; }
        public DateTime TimestampUtc { get; init; }
        public string CountryCode { get; init; }
        public bool Blocked { get; init; }
        public string UserAgent { get; init; }
    }
}
