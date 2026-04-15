using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using idiotAPI.Models;
using System.Security.Claims;


namespace idiotAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var id) ? id : 0;
        }

        // POST: api/messages/send
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            int myId = GetCurrentUserId();

            // Verify recipient exists
            var recipient = await _context.Users.FindAsync(dto.RecipientId);
            if (recipient == null) return NotFound("Recipient not found.");

            var message = new Message
            {
                SenderId = myId,
                RecipientId = dto.RecipientId,
                Content = dto.Content
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(message);
        }

        // GET: api/messages/conversation/{userId}
        // Gets all messages between Me and the other user
        [HttpGet("conversation/{userId}")]
        public async Task<IActionResult> GetConversation(int userId)
        {
            int myId = GetCurrentUserId();

            var messages = await _context.Messages
                .Where(m =>
                    (m.SenderId == myId && m.RecipientId == userId) ||
                    (m.SenderId == userId && m.RecipientId == myId))
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    m.Id,
                    SenderId = m.SenderId,
                    RecipientId = m.RecipientId,
                    SenderName = m.Sender != null ? m.Sender.Username : "Unknown",
                    m.Content,
                    m.SentAt
                })
                .ToListAsync();

            return Ok(messages);
        }
    }

    // Simple DTO for sending messages
    public class SendMessageDto
    {
        public int RecipientId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
