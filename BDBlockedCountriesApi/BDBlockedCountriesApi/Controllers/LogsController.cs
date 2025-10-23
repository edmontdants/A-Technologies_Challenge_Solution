using BDBlockedCountriesApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BDBlockedCountriesApi.Controllers
{
    [ApiController]
    [Route("api/logs")]
    public class LogsController : ControllerBase
    {
        private readonly IBlockedAttemptsLogRepository _logs;
        public LogsController(IBlockedAttemptsLogRepository logs) => _logs = logs;

        [HttpGet("blocked-attempts")]
        public IActionResult GetBlockedAttempts([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 500);
            var all = _logs.GetAll();
            var total = all.Count();
            var items = all.Skip((page - 1) * pageSize).Take(pageSize);
            return Ok(new { items, page, pageSize, total });
        }
    }
}
