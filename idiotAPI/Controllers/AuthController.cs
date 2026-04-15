using idiotAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace idiotAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // DTOs for input
        public class LoginDto { public string Username { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; }
        public class RegisterDto { public string Username { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            // Check if user exists
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                return BadRequest("Username already taken.");

            // Hash Password
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User created successfully." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
                return Unauthorized("Invalid username or password.");

            // Verify Password
            bool isVerified = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isVerified)
                return Unauthorized("Invalid username or password.");

            // Generate Token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("MY KEY MUST BE LONG OR IT WILL ERROR HAHAHAHAHHAHA I HATE MY LIFE 10/10" ?? "FallbackKeyForDev"));
            // Note: Ideally, read the key from appsettings, but for this simple tutorial we match Program.cs

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "https://localhost",
                audience: "https://localhost",
                claims: new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()) },
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                userId = user.Id,
                username = user.Username
            });
        }
    }
}
