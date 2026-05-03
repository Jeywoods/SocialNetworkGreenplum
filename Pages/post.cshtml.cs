using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;

namespace GreenswampSite.Pages
{
    public class PostModel : PageModel
    {
        private readonly AppDbContext _context;

        public PostModel(AppDbContext context)
        {
            _context = context;
        }

        public Post? Post { get; set; }
        public List<Interaction> Comments { get; set; } = new();
        public int LikesCount { get; set; }
        public int ReribbsCount { get; set; }
        public int CommentsCount { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Post = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Event)
                .Include(p => p.Interactions)
                .FirstOrDefaultAsync(p => p.post_id == id);

            if (Post == null)
            {
                return NotFound();
            }

            Comments = await _context.Interactions
                .Include(i => i.User)
                .Where(i => i.post_id == id && i.interaction_type == "comment")
                .OrderByDescending(i => i.created_at)
                .ToListAsync();

            LikesCount = Post.Interactions?.Count(i => i.interaction_type == "like") ?? 0;
            ReribbsCount = Post.Interactions?.Count(i => i.interaction_type == "reribb") ?? 0;
            CommentsCount = Comments.Count;

            return Page();
        }
    }
}