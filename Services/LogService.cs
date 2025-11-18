using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using VKBot.Web.Data;
using VKBot.Web.Models;
using System.Linq;

namespace VKBot.Web.Services
{
    public class LogService
    {
        private readonly BotDbContext _db;
        public LogService(BotDbContext db) => _db = db;

        public async Task<List<LogEntry>> GetLatestAsync(int limit = 100) =>
            await _db.Logs.OrderByDescending(l => l.Timestamp).Take(limit).ToListAsync();

        public async Task AddAsync(LogEntry entry)
        {
            _db.Logs.Add(entry);
            await _db.SaveChangesAsync();
        }
    }
}
