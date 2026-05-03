using System.ComponentModel.DataAnnotations;

namespace GreenswampSite.Models
{
    public class Auth
    {
        [Key]
        public int user_id { get; set; }

        [Required]
        public string password_hash { get; set; } = string.Empty;

        public DateTime? last_login { get; set; }
        public string? reset_token { get; set; }
        public DateTime? token_expiry { get; set; }

        public virtual User? User { get; set; }
    }
}