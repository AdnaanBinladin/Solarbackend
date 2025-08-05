using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Iotbackend2025.Data;
using Iotbackend2025.Models;

namespace Iotbackend2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventoryController(AppDbContext context) => _context = context;

        // Existing endpoint: returns ALL inventory items (no filtering)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetInventory() =>
            await _context.Inventory.Include(i => i.Product).Include(i => i.Store).ToListAsync();

        // NEW endpoint: inventories filtered by userId
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetInventoryByUser(int userId)
        {
            var inventories = await _context.Inventory
                .Include(i => i.Product)
                .Include(i => i.Store)
                .Where(i => i.Store.UserId == userId)
                .ToListAsync();

            return inventories;
        }

        // OPTIONAL: inventories filtered by storeId
        [HttpGet("store/{storeId}")]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetInventoryByStore(int storeId)
        {
            var inventories = await _context.Inventory
                .Include(i => i.Product)
                .Where(i => i.StoreId == storeId)
                .ToListAsync();

            return inventories;
        }

        [HttpPost]
        public async Task<ActionResult<Inventory>> PostInventory(Inventory item)
        {
            _context.Inventory.Add(item);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInventory), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventory(int id, Inventory item)
        {
            if (id != item.Id) return BadRequest();
            _context.Entry(item).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound();
            _context.Inventory.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
