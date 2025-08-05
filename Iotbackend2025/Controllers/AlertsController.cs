using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Iotbackend2025.Data;
using Iotbackend2025.Models;

namespace Iotbackend2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlertsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alert>>> GetAlerts() =>
            await _context.Alerts.ToListAsync();

        [HttpPost]
        public async Task<ActionResult<Alert>> PostAlert(Alert alert)
        {
            alert.Timestamp = DateTime.Now;
            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAlerts), new { id = alert.Id }, alert);
        }
    }
}
