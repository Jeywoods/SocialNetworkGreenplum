using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;

namespace GreenswampSite.Controllers;

public class PostController : Controller
{
    private readonly AppDbContext _context;

    public PostController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int id)
    {
        var post = await _context.Posts
            .Include(p => p.User)
            // .Include(p => p.Event)  // Временно убрано
            .Include(p => p.Interactions)
            .FirstOrDefaultAsync(p => p.post_id == id);

        if (post == null)
            return NotFound();

        var comments = await _context.Interactions
            .Include(i => i.User)
            .Where(i => i.post_id == id && i.interaction_type == "comment")
            .OrderByDescending(i => i.created_at)
            .ToListAsync();

        ViewBag.Post = post;
        ViewBag.Comments = comments;
        ViewBag.LikesCount = post.Interactions?.Count(i => i.interaction_type == "like") ?? 0;
        ViewBag.ReribbsCount = post.Interactions?.Count(i => i.interaction_type == "reribb") ?? 0;
        ViewBag.CommentsCount = comments.Count;

        return View();
    }
}