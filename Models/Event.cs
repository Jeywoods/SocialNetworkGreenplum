using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class Event
    {
        [Key]
        public int event_id { get; set; }

        [Required]
        public int post_id { get; set; }

        public DateTime event_time { get; set; }

        [Required]
        public string location { get; set; } = string.Empty;

        public string? host_org { get; set; }
        public int? rsvp_count { get; set; }
        public int? max_capacity { get; set; }

        public virtual Post? Post { get; set; }
    }
}