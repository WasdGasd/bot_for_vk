using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VKBot.Web.Services;
using VKBot.Web.Models;

namespace VKBot.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommandsController : ControllerBase
    {
        private readonly CommandService _service;
        public CommandsController(CommandService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _service.GetByIdAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Command cmd)
        {
            if (cmd == null) return BadRequest();
            var created = await _service.CreateAsync(cmd);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int?}")]
        public async Task<IActionResult> Update(int? id, [FromBody] Command cmd)
        {
            if (cmd == null) return BadRequest();
            if (id.HasValue) cmd.Id = id.Value;
            var ok = await _service.UpdateAsync(cmd);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
