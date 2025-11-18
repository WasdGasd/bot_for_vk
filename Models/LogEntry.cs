using System;

namespace VKBot.Web.Models
{
    public class LogEntry
    {
        public int Id { get; set; }
        public string Level { get; set; } = "Info";
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
