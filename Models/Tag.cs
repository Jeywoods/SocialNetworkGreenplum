using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class Tag
    {
        [Key]
        public int tag_id { get; set; }

        [Required]
        public string tag_name { get; set; } = string.Empty;

        public DateTime created_at { get; set; }
        public int usage_count { get; set; }

        public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
}