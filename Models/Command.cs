using System;

namespace VKBot.Web.Models
{
    public class Command
    {
        public int Id { get; set; }
        public string Trigger { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
