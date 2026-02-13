using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test01Backend.Data;
using Test01Backend.Models;

namespace Test01Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<users>>> GetUsers()
        {
            return await _context.users.OrderBy(u => u.id).ToListAsync();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<users>> GetUser(int id)
        {
            var user = await _context.users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new { message = "ไม่พบข้อมูลผู้ใช้งาน" });
            }

            return user;
        }

        [HttpPost]
        public async Task<ActionResult<users>> PostUser(users user)
        {
            if (user == null)
            {
                return BadRequest(new { message = "ข้อมูลไม่ถูกต้อง" });
            }

            _context.users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.id }, user);
        }
    }
}