using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VKBot.Web.Services;

namespace VKBot.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController : ControllerBase
    {
        private readonly StatisticsService _stats;
        public StatsController(StatisticsService stats) => _stats = stats;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _stats.GetStatsAsync());
    }
}
