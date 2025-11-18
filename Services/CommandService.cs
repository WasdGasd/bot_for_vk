using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using VKBot.Web.Data;
using VKBot.Web.Models;
using System.Linq;

namespace VKBot.Web.Services
{
    public class CommandService
    {
        private readonly BotDbContext _db;
        public CommandService(BotDbContext db) => _db = db;

        public async Task<List<Command>> GetAllAsync() => await _db.Commands.OrderBy(c => c.Id).ToListAsync();
        public async Task<Command?> GetByIdAsync(int id) => await _db.Commands.FindAsync(id);
        public async Task<Command> CreateAsync(Command cmd)
        {
            _db.Commands.Add(cmd);
            await _db.SaveChangesAsync();
            return cmd;
        }
        public async Task<bool> UpdateAsync(Command cmd)
        {
            var existing = await _db.Commands.FindAsync(cmd.Id);
            if (existing == null) return false;
            existing.Trigger = cmd.Trigger;
            existing.Response = cmd.Response;
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.Commands.FindAsync(id);
            if (e == null) return false;
            _db.Commands.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
