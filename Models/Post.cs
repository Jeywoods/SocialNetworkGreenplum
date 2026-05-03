using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class Post
    {
        [Key]
        public int post_id { get; set; }

        [Required]
        public int user_id { get; set; }

        [Required]
        public string content { get; set; } = string.Empty;

        [Required]
        public string post_type { get; set; } = string.Empty;

        public string? media_url { get; set; }
        public string? media_type { get; set; }
        public string? alt_text { get; set; }
        public string? thumbnail_url { get; set; }
        public DateTime created_at { get; set; }
        public int? parent_post_id { get; set; }

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual Post? ParentPost { get; set; }
        public virtual ICollection<Post> Replies { get; set; } = new List<Post>();
        public virtual ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
        public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
        public virtual Event? Event { get; set; }
    }
}