using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class Interaction
    {
        [Key]
        public int interaction_id { get; set; }

        [Required]
        public int user_id { get; set; }

        [Required]
        public int post_id { get; set; }

        [Required]
        public string interaction_type { get; set; } = string.Empty;

        public DateTime created_at { get; set; }
        public string? content { get; set; }

        public virtual User? User { get; set; }
        public virtual Post? Post { get; set; }
    }
}