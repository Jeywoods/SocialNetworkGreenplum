using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;

namespace GreenswampSite.Controllers;

public class ProfileController : Controller
{
    private readonly AppDbContext _context;

    public ProfileController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string username)
    {
        if (string.IsNullOrEmpty(username))
            return NotFound();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.username == username);

        if (user == null)
            return NotFound();

        var posts = await _context.Posts
            .Include(p => p.User)
            .Include(p => p.Interactions)
            .Where(p => p.user_id == user.user_id && p.parent_post_id == null)
            .OrderByDescending(p => p.created_at)
            .ToListAsync();

        ViewBag.User = user;
        ViewBag.UserPosts = posts;
        ViewBag.FollowersCount = 58;
        ViewBag.FollowingCount = 120;

        return View();
    }
}