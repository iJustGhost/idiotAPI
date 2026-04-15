using idiotAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace idiotAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BlogController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BlogController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var id) ? id : 0;
        }

        // POST: api/blog
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostDto dto)
        {
            int myId = GetCurrentUserId();

            var post = new BlogPost
            {
                AuthorId = myId,
                Content = dto.Content
            };

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();

            return Ok(post);
        }

        // GET: api/blog/feed
        // Returns posts from ME + posts from MY CONTACTS
        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed()
        {
            int myId = GetCurrentUserId();

            // 1. Get the IDs of people I am following
            var contactIds = await _context.Contacts
                .Where(c => c.UserId == myId)
                .Select(c => c.ContactUserId)
                .ToListAsync();

            // 2. Add MYSELF to the list (so I see my own posts in the feed)
            contactIds.Add(myId);

            // 3. Fetch posts where the Author is in that list
            var feed = await _context.BlogPosts
                .Where(p => contactIds.Contains(p.AuthorId))
                .OrderByDescending(p => p.PostedAt) // Newest first
                .Select(p => new
                {
                    p.Id,
                    p.Content,
                    p.PostedAt,
                    AuthorName = p.Author != null ? p.Author.Username : "Unknown",
                    IsMyPost = p.AuthorId == myId
                })
                .ToListAsync();

            return Ok(feed);
        }
    }

    public class CreatePostDto
    {
        public string Content { get; set; } = string.Empty;
    }
}
