using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Iotbackend2025.Data;
using Iotbackend2025.Models;

namespace Iotbackend2025.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public StoresController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/stores
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Store>>> GetStores()
    {
        return await _context.Stores.ToListAsync();
    }

    // GET: api/stores/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Store>> GetStore(int id)
    {
        var store = await _context.Stores.FindAsync(id);
        if (store == null)
            return NotFound();

        return store;
    }

    // POST: api/stores
    [HttpPost]
    public async Task<ActionResult<Store>> PostStore(Store store)
    {
        _context.Stores.Add(store);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStore), new { id = store.StoreId }, store);
    }

    // PUT: api/stores/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutStore(int id, Store store)
    {
        if (id != store.StoreId)
            return BadRequest();

        _context.Entry(store).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Stores.Any(e => e.StoreId == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/stores/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStore(int id)
    {
        var store = await _context.Stores.FindAsync(id);
        if (store == null)
            return NotFound();

        _context.Stores.Remove(store);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
