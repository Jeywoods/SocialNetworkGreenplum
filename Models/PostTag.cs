using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class PostTag
    {
        [Key]
        public int post_id { get; set; }

        [Key]
        public int tag_id { get; set; }

        public virtual Post? Post { get; set; }
        public virtual Tag? Tag { get; set; }
    }
}