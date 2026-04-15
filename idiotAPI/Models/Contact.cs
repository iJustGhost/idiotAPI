using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace idiotAPI.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }       // The person who owns the contact list
        public int ContactUserId { get; set; } // The person being added

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties (optional, helps with LINQ queries)
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [ForeignKey(nameof(ContactUserId))]
        public User? ContactUser { get; set; }
    }
}
