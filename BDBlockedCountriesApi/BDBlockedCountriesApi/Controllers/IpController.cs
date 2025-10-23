using BDBlockedCountriesApi.Models.Dtos;
using BDBlockedCountriesApi.Repositories;
using BDBlockedCountriesApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BDBlockedCountriesApi.Controllers
{
    [ApiController]
    [Route("api/ip")]
    public class IpController : ControllerBase
    {
        private readonly IGeoService _geo;
        private readonly IBlockedCountriesRepository _blocked;
        private readonly IBlockedAttemptsLogRepository _logs;
        
        public IpController(IGeoService geo, IBlockedCountriesRepository blocked, IBlockedAttemptsLogRepository logs)
        {
            _geo = geo;
            _blocked = blocked;
            _logs = logs;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress)
        {
            var ip = ipAddress ?? GetCallerIp(HttpContext);
            if (string.IsNullOrWhiteSpace(ip) || !IPAddress.TryParse(ip, out _)) return BadRequest(new { error = "invalid_ip" });

            IpLookupResponse geoInfo;
            try
            {
                geoInfo = await _geo.LookupIpAsync(ip);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new { error = "geo_provider_error", details = ex.Message });
            }

            return Ok(geoInfo);
        }

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock([FromQuery] string? ipAddress)
        {
            var ip = ipAddress ?? GetCallerIp(HttpContext);
            if (string.IsNullOrWhiteSpace(ip) || !IPAddress.TryParse(ip, out _)) return BadRequest(new { error = "invalid_ip" });

            IpLookupResponse geoInfo;
            try
            {
                geoInfo = await _geo.LookupIpAsync(ip);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new { error = "geo_provider_error", details = ex.Message });
            }

            var countryCode = geoInfo.CountryCode ?? string.Empty;
            var blocked = _blocked.Exists(countryCode);

            _logs.Add(new BlockedAttemptLog
            {
                IpAddress = ip,
                TimestampUtc = DateTime.UtcNow,
                CountryCode = countryCode,
                Blocked = blocked,
                UserAgent = Request.Headers["User-Agent"].FirstOrDefault()
            });

            return Ok(new { ip = geoInfo.Ip ?? ip, countryCode, countryName = geoInfo.CountryName, blocked });
        }

        private static string? GetCallerIp(HttpContext ctx)
        {
            if (ctx.Request.Headers.TryGetValue("X-Forwarded-For", out var fwd) && !string.IsNullOrWhiteSpace(fwd))
            {
                return fwd.ToString().Split(',').First().Trim();
            }
            return ctx.Connection.RemoteIpAddress?.ToString();
        }
    }
}
