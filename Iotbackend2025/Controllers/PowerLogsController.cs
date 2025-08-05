using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Iotbackend2025.Data;
using Iotbackend2025.Models;

namespace Iotbackend2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PowerLogsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PowerLogsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PowerLog>>> GetLogs() =>
            await _context.PowerLogs.ToListAsync();

        [HttpPost]
        public async Task<ActionResult<PowerLog>> PostLog(PowerLog log)
        {
            log.Timestamp = DateTime.Now;
            _context.PowerLogs.Add(log);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLogs), new { id = log.Id }, log);
        }

        [HttpGet("status/{storeId}")]
        public async Task<ActionResult<IEnumerable<PowerLog>>> GetLatestByStore(int storeId)
        {
            var logs = await _context.PowerLogs
                .Where(p => p.StoreId == storeId)
                .OrderByDescending(p => p.Timestamp)
                .Take(1)
                .ToListAsync();

            return logs;
        }
    }
}
