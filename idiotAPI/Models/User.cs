using System.ComponentModel.DataAnnotations;

namespace idiotAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)] // Keep usernames short
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty; // Hashed password!!

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
