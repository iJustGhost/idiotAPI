using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace idiotAPI.Models
{
    public class BlogPost
    {
        [Key]
        public int Id { get; set; }

        public int AuthorId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Content { get; set; } = string.Empty;

        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(AuthorId))]
        public User? Author { get; set; }
    }
}