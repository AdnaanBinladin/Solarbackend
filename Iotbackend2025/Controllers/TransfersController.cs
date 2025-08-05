using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Iotbackend2025.Data;
using Iotbackend2025.Models;

namespace Iotbackend2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransfersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransfersController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transfer>>> GetTransfers()
        {
            return await _context.Transfers
    .Include(t => t.Product)
    .Include(t => t.FromStore)
    .Include(t => t.ToStore)
    .ToListAsync();

        }


        [HttpPost]
        public async Task<ActionResult<Transfer>> PostTransfer(Transfer transfer)
        {
            transfer.Timestamp = DateTime.Now;
            _context.Transfers.Add(transfer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTransfers), new { id = transfer.Id }, transfer);
        }
    }
}
