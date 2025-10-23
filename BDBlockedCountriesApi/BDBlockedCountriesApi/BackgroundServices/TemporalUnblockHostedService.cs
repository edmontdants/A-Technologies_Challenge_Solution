using BDBlockedCountriesApi.Repositories;

namespace BDBlockedCountriesApi.BackgroundServices
{
    public class TemporalUnblockHostedService : BackgroundService
    {
        private readonly IBlockedCountriesRepository _repo;
        private readonly ILogger<TemporalUnblockHostedService> _log;
        private readonly TimeSpan _interval;
        public TemporalUnblockHostedService(IBlockedCountriesRepository repo, IConfiguration cfg, ILogger<TemporalUnblockHostedService> log)
        {
            _repo = repo;
            _log = log;
            var minutes = cfg.GetValue<int>("TemporalBlock:CleanupIntervalMinutes", 5);
            _interval = TimeSpan.FromMinutes(Math.Max(1, minutes));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _log.LogInformation("TemporalUnblockHostedService starting with interval {Interval}", _interval);
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.UtcNow;
                    var expired = _repo.GetTemporalExpired(now).ToList();
                    foreach (var item in expired)
                    {
                        if (_repo.TryRemove(item.CountryCode, out _))
                        {
                            _log.LogInformation("Removed expired temporal block {Country}", item.CountryCode);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Error while cleaning temporal blocks");
                }

                try { await Task.Delay(_interval, stoppingToken); } catch (TaskCanceledException) { }
            }
        }
    }
}
