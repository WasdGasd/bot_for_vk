using System.Threading.Tasks;
using VKBot.Web.Data;
using VKBot.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace VKBot.Web.Services
{
    public class StatisticsService
    {
        private readonly BotDbContext _db;
        public StatisticsService(BotDbContext db) => _db = db;

        public async Task<StatsDto> GetStatsAsync()
        {
            return new StatsDto
            {
                TotalCommands = await _db.Commands.CountAsync(),
                TotalLogs = await _db.Logs.CountAsync()
            };
        }
    }
}
