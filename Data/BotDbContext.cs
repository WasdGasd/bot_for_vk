using Microsoft.EntityFrameworkCore;
using VKBot.Web.Models;

namespace VKBot.Web.Data
{
    public class BotDbContext : DbContext
    {
        public BotDbContext(DbContextOptions<BotDbContext> options) : base(options) { }

        public DbSet<Command> Commands { get; set; }
        public DbSet<LogEntry> Logs { get; set; }
    }
}
