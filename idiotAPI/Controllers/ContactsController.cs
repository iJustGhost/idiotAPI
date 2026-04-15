using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using idiotAPI.Models;
using System.Security.Claims;

namespace idiotAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Must be logged in
    public class ContactsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactsController(AppDbContext context)
        {
            _context = context;
        }

        // Helper to get the current logged-in user's ID
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var id) ? id : 0;
        }

        // GET: api/contacts
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetMyContacts()
        {
            int myId = GetCurrentUserId();

            var contacts = await _context.Contacts
                .Where(c => c.UserId == myId)
                .Include(c => c.ContactUser)
                .Select(c => new
                {
                    Id = c.Id,
                    UserId = c.ContactUserId,
                    c.ContactUser.Username,
                    c.AddedAt
                })
                .ToListAsync();

            return Ok(contacts);
        }

        // POST: api/contacts/add?username=bob
        [HttpPost("add")]
        public async Task<IActionResult> AddContact([FromQuery] string username)
        {
            int myId = GetCurrentUserId();

            // Find the target user
            var targetUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (targetUser == null) return NotFound("User not found.");
            if (targetUser.Id == myId) return BadRequest("You cannot add yourself.");

            // Check if already added
            var exists = await _context.Contacts.AnyAsync(c => c.UserId == myId && c.ContactUserId == targetUser.Id);
            if (exists) return BadRequest("Contact already exists.");

            var contact = new Contact
            {
                UserId = myId,
                ContactUserId = targetUser.Id
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Contact added." });
        }

        // DELETE: api/contacts/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveContact(int id)
        {
            int myId = GetCurrentUserId();

            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == myId);

            if (contact == null) return NotFound();

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Contact removed." });
        }
    }
}
