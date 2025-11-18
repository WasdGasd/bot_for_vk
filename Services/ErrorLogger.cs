using System;
using System.Threading.Tasks;
using VKBot.Web.Services;
using VKBot.Web.Models;

namespace VKBot.Web.Services
{
    // Simple helper to write logs to DB; wrapped as singleton
    public class ErrorLogger
    {
        private readonly LogService _logs;
        public ErrorLogger(LogService logs) => _logs = logs;

        public async Task LogAsync(string level, string message)
        {
            try
            {
                var entry = new LogEntry { Level = level, Message = message, Timestamp = DateTime.UtcNow };
                await _logs.AddAsync(entry);
            }
            catch
            {
                // swallow to avoid recursive logging failure
            }
        }
    }
}
