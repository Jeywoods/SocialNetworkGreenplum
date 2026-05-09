using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;

namespace GreenswampSite.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class InteractionApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<Auth> _userManager;

    public InteractionApiController(AppDbContext context, UserManager<Auth> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost("like")]
    public async Task<IActionResult> ToggleLike([FromBody] InteractionRequest request)
    {
        return await ToggleInteraction(request.PostId, "like");
    }

    [HttpPost("reribb")]
    public async Task<IActionResult> ToggleReribb([FromBody] InteractionRequest request)
    {
        return await ToggleInteraction(request.PostId, "reribb");
    }

    [HttpPost("comment")]
    public async Task<IActionResult> AddComment([FromBody] CommentRequest request)
    {
        if (string.IsNullOrEmpty(request.Content))
        {
            return BadRequest(new { error = "Comment content is required" });
        }

        return await AddInteraction(request.PostId, "comment", request.Content);
    }

    private async Task<IActionResult> ToggleInteraction(int postId, string type)
    {
        var auth = await _userManager.GetUserAsync(User);
        if (auth == null)
        {
            return Unauthorized(new { error = "User not found" });
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.AuthId == auth.Id);
        if (user == null)
        {
            return Unauthorized(new { error = "User profile not found" });
        }

        var post = await _context.Posts.FindAsync(postId);
        if (post == null)
        {
            return NotFound(new { error = "Post not found" });
        }

        var existing = await _context.Interactions
            .FirstOrDefaultAsync(i => i.user_id == user.user_id && i.post_id == postId && i.interaction_type == type);

        if (existing != null)
        {
            _context.Interactions.Remove(existing);
            await _context.SaveChangesAsync();
            var count = await _context.Interactions.CountAsync(i => i.post_id == postId && i.interaction_type == type);
            return Ok(new { success = true, count = count, action = "removed" });
        }
        else
        {
            var interaction = new Interaction
            {
                user_id = user.user_id,
                post_id = postId,
                interaction_type = type,
                created_at = DateTime.Now
            };
            _context.Interactions.Add(interaction);
            await _context.SaveChangesAsync();
            var count = await _context.Interactions.CountAsync(i => i.post_id == postId && i.interaction_type == type);
            return Ok(new { success = true, count = count, action = "added" });
        }
    }

    private async Task<IActionResult> AddInteraction(int postId, string type, string? content = null)
    {
        var auth = await _userManager.GetUserAsync(User);
        if (auth == null)
        {
            return Unauthorized(new { error = "User not found" });
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.AuthId == auth.Id);
        if (user == null)
        {
            return Unauthorized(new { error = "User profile not found" });
        }

        var interaction = new Interaction
        {
            user_id = user.user_id,
            post_id = postId,
            interaction_type = type,
            created_at = DateTime.Now,
            content = content
        };

        _context.Interactions.Add(interaction);
        await _context.SaveChangesAsync();

        var count = await _context.Interactions.CountAsync(i => i.post_id == postId && i.interaction_type == type);

        return Ok(new { success = true, count = count });
    }
}

public class InteractionRequest
{
    public int PostId { get; set; }
}

public class CommentRequest
{
    public int PostId { get; set; }
    public string Content { get; set; } = string.Empty;
}