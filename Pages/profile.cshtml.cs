using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;

namespace GreenswampSite.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly AppDbContext _context;

        public ProfileModel(AppDbContext context)
        {
            _context = context;
        }

        public new User? User { get; set; }
        public List<Post> UserPosts { get; set; } = new();
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }

        public async Task<IActionResult> OnGetAsync(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }

            User = await _context.Users
                .FirstOrDefaultAsync(u => u.username == username);

            if (User == null)
            {
                return NotFound();
            }

            UserPosts = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Interactions)
                .Where(p => p.user_id == User.user_id && p.parent_post_id == null)
                .OrderByDescending(p => p.created_at)
                .ToListAsync();

            FollowersCount = 58;
            FollowingCount = 120;

            return Page();
        }
    }
}