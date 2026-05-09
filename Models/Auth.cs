using Microsoft.AspNetCore.Identity;

namespace GreenswampSite.Models
{
    public class Auth : IdentityUser
    {
        public string? DisplayName { get; set; }
        public DateTime? last_login { get; set; }
        public string? reset_token { get; set; }
        public DateTime? token_expiry { get; set; }
    }
}