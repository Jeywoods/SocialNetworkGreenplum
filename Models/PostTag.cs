namespace GreenswampSite.Models
{
    public class PostTag
    {
        public int post_id { get; set; }
        public int tag_id { get; set; }

        public virtual Post? Post { get; set; }
        public virtual Tag? Tag { get; set; }
    }
}