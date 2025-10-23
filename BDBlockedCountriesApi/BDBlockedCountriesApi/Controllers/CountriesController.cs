using BDBlockedCountriesApi.Models.Dtos;
using BDBlockedCountriesApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BDBlockedCountriesApi.Controllers
{
    [ApiController]
    [Route("api/countries")]
    public class CountriesController : ControllerBase
    {
        private readonly IBlockedCountriesRepository _repo;
        public CountriesController(IBlockedCountriesRepository repo) => _repo = repo;

        [HttpPost("block")]
        public IActionResult AddBlock([FromBody] AddBlockedCountryRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.CountryCode) || req.CountryCode.Length != 2)
                return BadRequest(new { error = "countryCode must be 2 letters" });

            var code = req.CountryCode.Trim().ToUpperInvariant();
            var added = _repo.TryAdd(new BlockedCountry { CountryCode = code, CountryName = code, IsTemporal = false });
            if (!added) return Conflict(new { error = "already_blocked" });
            return CreatedAtAction(null, new { countryCode = code });
        }


        [HttpPost("temporal-block")]
        public IActionResult TemporalBlock([FromBody] TemporalBlockRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.CountryCode) || req.CountryCode.Length != 2)
                return BadRequest(new { error = "countryCode must be 2 letters" });
            if (req.DurationMinutes < 1 || req.DurationMinutes > 1440)
                return BadRequest(new { error = "durationMinutes must be between 1 and 1440" });

            var code = req.CountryCode.Trim().ToUpperInvariant();
            if (_repo.Exists(code)) return Conflict(new { error = "already_blocked" });

            var expires = DateTime.UtcNow.AddMinutes(req.DurationMinutes);
            var added = _repo.TryAdd(new BlockedCountry { CountryCode = code, CountryName = code, IsTemporal = true, ExpiresAtUtc = expires });
            if (!added) return Conflict(new { error = "already_blocked" });
            return CreatedAtAction(null, new { countryCode = code, expiresAtUtc = expires });
        }

        [HttpDelete("block/{countryCode}")]
        public IActionResult DeleteBlock(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode)) return BadRequest();
            if (!_repo.TryRemove(countryCode, out _)) return NotFound();
            return NoContent();
        }

        [HttpGet("blocked")]
        public IActionResult GetBlocked([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? filter = null)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var items = _repo.GetAll();
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var f = filter.Trim();
                items = items.Where(i => i.CountryCode.Contains(f, StringComparison.InvariantCultureIgnoreCase) || i.CountryName.Contains(f, StringComparison.InvariantCultureIgnoreCase));
            }
            var total = items.Count();
            var pageItems = items.Skip((page - 1) * pageSize).Take(pageSize);
            return Ok(new { items = pageItems, page, pageSize, total });
        }
    }
}
