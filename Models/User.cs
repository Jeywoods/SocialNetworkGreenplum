using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class User
    {
        [Key]
        public int user_id { get; set; }

        [Required]
        public string username { get; set; } = string.Empty;

        [Required]
        public string display_name { get; set; } = string.Empty;

        public string? avatar_url { get; set; }
        public string? bio { get; set; }
        public DateTime created_at { get; set; }
        public bool is_active { get; set; }

        // Связь с Auth (без FOREIGN KEY в БД)
        public string? AuthId { get; set; }

        // Navigation properties
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
        public virtual ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    }
}