using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Iotbackend2025.Data;
using Iotbackend2025.Models;

namespace Iotbackend2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers() =>
            await _context.Users.ToListAsync();
    }
}
