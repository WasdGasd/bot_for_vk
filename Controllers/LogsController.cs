using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VKBot.Web.Services;

namespace VKBot.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly LogService _logs;
        public LogsController(LogService logs) => _logs = logs;

        [HttpGet]
        public async Task<IActionResult> GetLatest([FromQuery]int limit = 100)
        {
            var items = await _logs.GetLatestAsync(limit);
            return Ok(items);
        }
    }
}
